using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using ENC.API.Interfaces.Data;

namespace ENC.API.Data.Initialization
{
    public class DatabaseSchemaInitializer : IDatabaseSchemaInitializer
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<DatabaseSchemaInitializer> _logger;
        private readonly string _baselineSchemaPath;

        // List of required business tables in dependency order
        private static readonly string[] RequiredTables = new[]
        {
            "MST_ConstructionSite",
            "MST_Material",
            "MST_Unit",
            "SEC_User",
            "MST_Vendor",
            "MST_WorkTypes",
            "MST_UserWiseConstructionSite",
            "OPE_Attachment",
            "OPE_ICJ",
            "OPE_MaterialConsumption",
            "OPE_MaterialReceipt",
            "OPE_MaterialTransfer",
            "OPE_VendorPayment"
        };

        public DatabaseSchemaInitializer(
            IDbConnectionFactory connectionFactory,
            ILogger<DatabaseSchemaInitializer> logger,
            IWebHostEnvironment environment)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _baselineSchemaPath = Path.Combine(environment.ContentRootPath, "Database", "Schema", "001_InitialSchema.sql");
        }

        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Starting database schema initialization");

            // Verify all required tables exist
            var missingTables = await GetMissingTablesAsync(cancellationToken);

            if (missingTables.Count == 0)
            {
                _logger.LogInformation("All {Count} required business tables already exist", RequiredTables.Length);
                
                // Validate existing schema compatibility
                await ValidateSchemaAsync(cancellationToken);
                return;
            }

            _logger.LogWarning("Missing {Count} required tables: {Tables}", missingTables.Count, string.Join(", ", missingTables));

            // If baseline schema file exists, execute it
            if (File.Exists(_baselineSchemaPath))
            {
                _logger.LogInformation("Applying baseline schema from: {Path}", _baselineSchemaPath);
                await ExecuteBaselineSchemaAsync(cancellationToken);
            }
            else
            {
                _logger.LogWarning("Baseline schema file not found at: {Path}", _baselineSchemaPath);
            }

            // Verify again after initialization
            missingTables = await GetMissingTablesAsync(cancellationToken);
            if (missingTables.Count > 0)
            {
                throw new InvalidOperationException($"Schema initialization incomplete. Missing tables: {string.Join(", ", missingTables)}");
            }

            _logger.LogInformation("Database schema initialization completed successfully");
        }

        private async Task<List<string>> GetMissingTablesAsync(CancellationToken cancellationToken)
        {
            var missing = new List<string>();

            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            foreach (var table in RequiredTables)
            {
                var checkScript = $@"
                    SELECT CASE WHEN EXISTS (
                        SELECT 1 FROM INFORMATION_SCHEMA.TABLES 
                        WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = '{table}'
                    ) THEN 1 ELSE 0 END";

                using var command = new SqlCommand(checkScript, sqlConnection);
                var result = await command.ExecuteScalarAsync(cancellationToken);
                
                if (result is int value && value == 0)
                {
                    missing.Add(table);
                }
            }

            return missing;
        }

        private async Task ExecuteBaselineSchemaAsync(CancellationToken cancellationToken)
        {
            var script = await File.ReadAllTextAsync(_baselineSchemaPath, cancellationToken);
            
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            // Split by GO and execute each batch
            var batches = SplitScriptByGo(script);
            
            _logger.LogInformation("Executing baseline schema in {Count} batches", batches.Count);

            foreach (var batch in batches)
            {
                if (string.IsNullOrWhiteSpace(batch))
                {
                    continue;
                }

                using var command = new SqlCommand(batch, sqlConnection);
                command.CommandType = CommandType.Text;
                command.CommandTimeout = 120;

                try
                {
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to execute baseline schema batch: {Error}", ex.Message);
                    throw;
                }
            }
        }

        private async Task ValidateSchemaAsync(CancellationToken cancellationToken)
        {
            _logger.LogDebug("Validating existing schema compatibility");
            
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            // Verify primary keys exist
            foreach (var table in RequiredTables)
            {
                var pkCheck = $@"
                    SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
                    WHERE CONSTRAINT_TYPE = 'PRIMARY KEY' AND TABLE_NAME = '{table}'";

                using var command = new SqlCommand(pkCheck, sqlConnection);
                var result = await command.ExecuteScalarAsync(cancellationToken);
                
                if (result is int pkCount && pkCount == 0)
                {
                    _logger.LogWarning("Table {Table} has no primary key defined", table);
                }
            }

            // Verify critical foreign keys exist
            var fkChecks = new[]
            {
                ("MST_UserWiseConstructionSite", "SiteID", "MST_ConstructionSite"),
                ("MST_UserWiseConstructionSite", "UserID", "SEC_User"),
                ("OPE_ICJ", "SiteID", "MST_ConstructionSite"),
                ("OPE_ICJ", "MaterialID", "MST_Material"),
                ("OPE_MaterialConsumption", "SiteID", "MST_ConstructionSite"),
                ("OPE_MaterialConsumption", "MaterialID", "MST_Material"),
                ("OPE_MaterialReceipt", "SiteID", "MST_ConstructionSite"),
                ("OPE_MaterialReceipt", "VendorID", "MST_Vendor"),
                ("OPE_MaterialReceipt", "MaterialID", "MST_Material"),
                ("OPE_MaterialReceipt", "UnitID", "MST_Unit"),
                ("OPE_MaterialTransfer", "FromSiteID", "MST_ConstructionSite"),
                ("OPE_MaterialTransfer", "ToSiteID", "MST_ConstructionSite"),
                ("OPE_MaterialTransfer", "MaterialID", "MST_Material"),
                ("OPE_VendorPayment", "VendorID", "MST_Vendor"),
                ("OPE_Attachment", "UploadedByUserID", "SEC_User")
            };

            foreach (var (table, column, refTable) in fkChecks)
            {
                var fkCheck = $@"
                    SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS rc
                    JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE kcu ON rc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME
                    WHERE kcu.TABLE_NAME = '{table}' AND kcu.COLUMN_NAME = '{column}'";

                using var command = new SqlCommand(fkCheck, sqlConnection);
                var result = await command.ExecuteScalarAsync(cancellationToken);
                
                if (result is int fkCount && fkCount == 0)
                {
                    _logger.LogWarning("Table {Table} missing foreign key on {Column} referencing {RefTable}", table, column, refTable);
                }
            }

            _logger.LogDebug("Schema validation completed");
        }

        private static List<string> SplitScriptByGo(string script)
        {
            var batches = new List<string>();
            var lines = script.Split(new[] { '\r', '\n' }, StringSplitOptions.None);
            var currentBatch = new List<string>();

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (string.Equals(trimmed, "GO", StringComparison.OrdinalIgnoreCase))
                {
                    if (currentBatch.Count > 0)
                    {
                        batches.Add(string.Join("\n", currentBatch));
                        currentBatch.Clear();
                    }
                }
                else
                {
                    currentBatch.Add(line);
                }
            }

            if (currentBatch.Count > 0)
            {
                batches.Add(string.Join("\n", currentBatch));
            }

            return batches;
        }
    }
}