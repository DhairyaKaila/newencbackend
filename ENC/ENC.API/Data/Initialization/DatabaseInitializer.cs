using System.Data;
using MySqlConnector;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ENC.API.Configurations;
using ENC.API.Interfaces.Data;

namespace ENC.API.Data.Initialization
{
    public class DatabaseInitializer : IDatabaseInitializer
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly IDatabaseSchemaInitializer _schemaInitializer;
        private readonly IDatabaseMigrationService _migrationService;
        private readonly IStoredProcedureDeploymentService _spDeploymentService;
        private readonly ILogger<DatabaseInitializer> _logger;
        private readonly DatabaseInitializationOptions _options;
        private readonly IConfiguration _configuration;

        public DatabaseInitializer(
            IDbConnectionFactory connectionFactory,
            IDatabaseSchemaInitializer schemaInitializer,
            IDatabaseMigrationService migrationService,
            IStoredProcedureDeploymentService spDeploymentService,
            ILogger<DatabaseInitializer> logger,
            IOptions<DatabaseInitializationOptions> options,
            IConfiguration configuration)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
            _schemaInitializer = schemaInitializer ?? throw new ArgumentNullException(nameof(schemaInitializer));
            _migrationService = migrationService ?? throw new ArgumentNullException(nameof(migrationService));
            _spDeploymentService = spDeploymentService ?? throw new ArgumentNullException(nameof(spDeploymentService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            if (!_options.Enabled)
            {
                _logger.LogInformation("Database initialization is disabled via configuration");
                return;
            }

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Starting database initialization");

            try
            {
                // Step 1: Check/Create database
                await EnsureDatabaseExistsAsync(cancellationToken);

                // Step 2: Initialize schema (create missing tables)
                if (_options.InitializeSchema)
                {
                    await _schemaInitializer.InitializeAsync(cancellationToken);
                }
                else
                {
                    _logger.LogInformation("Schema initialization skipped via configuration");
                }

                // Step 3: Apply migrations
                if (_options.ApplyMigrations)
                {
                    await _migrationService.ApplyMigrationsAsync(cancellationToken);
                }

                // Step 4: Deploy stored procedures
                if (_options.DeployStoredProcedures)
                {
                    await _spDeploymentService.DeployAsync(cancellationToken);
                }

                // Step 5: Final verification
                await VerifyDatabaseReadinessAsync(cancellationToken);

                stopwatch.Stop();
                _logger.LogInformation("Database initialization completed successfully in {ElapsedMs}ms", stopwatch.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Database initialization failed after {ElapsedMs}ms: {Error}", stopwatch.ElapsedMilliseconds, ex.Message);
                throw;
            }
        }

        private async Task EnsureDatabaseExistsAsync(CancellationToken cancellationToken)
        {
            var databaseName = ResolveDatabaseName();

            _logger.LogInformation("Checking target database: {DatabaseName}", databaseName);

            using var serverConnection = (MySqlConnection)await _connectionFactory.CreateServerConnectionAsync(cancellationToken);

            var checkScript = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = @DatabaseName";
            using var checkCommand = new MySqlCommand(checkScript, serverConnection)
            {
                CommandTimeout = 30
            };
            checkCommand.Parameters.AddWithValue("@DatabaseName", databaseName);

            var count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync(cancellationToken) ?? 0);

            if (count > 0)
            {
                _logger.LogInformation("Database {DatabaseName} already exists", databaseName);
                return;
            }

            if (!_options.CreateDatabaseIfMissing)
            {
                throw new InvalidOperationException($"Database '{databaseName}' does not exist and CreateDatabaseIfMissing is disabled");
            }

            _logger.LogInformation("Creating database: {DatabaseName}", databaseName);

            var createScript = $"CREATE DATABASE `{SanitizeDatabaseName(databaseName)}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci";
            using var createCommand = new MySqlCommand(createScript, serverConnection)
            {
                CommandTimeout = 60
            };

            try
            {
                await createCommand.ExecuteNonQueryAsync(cancellationToken);
                _logger.LogInformation("Database created successfully: {DatabaseName}", databaseName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create database {DatabaseName}: {Error}", databaseName, ex.Message);
                throw;
            }
        }

        private string ResolveDatabaseName()
        {
            var connectionString = _configuration.GetConnectionString("MySqlConnection");

            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                var builder = new MySqlConnectionStringBuilder(connectionString);
                if (!string.IsNullOrEmpty(builder.Database))
                {
                    return builder.Database;
                }
            }

            var envName = Environment.GetEnvironmentVariable("DB_NAME");
            if (!string.IsNullOrWhiteSpace(envName))
            {
                return envName;
            }

            throw new InvalidOperationException("Database name not specified in MySQL connection configuration");
        }

        private async Task VerifyDatabaseReadinessAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Verifying database readiness");

            using var connection = (MySqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

            // Verify all required tables exist
            var requiredTables = new[]
            {
                "MST_ConstructionSite", "MST_Material", "MST_Unit", "MST_UserWiseConstructionSite",
                "MST_Vendor", "MST_WorkTypes", "OPE_Attachment", "OPE_ICJ", "OPE_MaterialConsumption",
                "OPE_MaterialReceipt", "OPE_MaterialTransfer", "OPE_VendorPayment", "SEC_User"
            };

            foreach (var table in requiredTables)
            {
                var checkScript = @"
                    SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES
                    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @TableName";

                using var command = new MySqlCommand(checkScript, connection);
                command.Parameters.AddWithValue("@TableName", table);
                var result = await command.ExecuteScalarAsync(cancellationToken);

                if (Convert.ToInt32(result ?? 0) == 0)
                {
                    throw new InvalidOperationException($"Required table missing: {table}");
                }
            }

            _logger.LogInformation("All {Count} required business tables verified", requiredTables.Length);

            // Verify migration history table
            var migrationTableCheck = @"
                SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES
                WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = '__SchemaMigrations'";

            using var migrationCommand = new MySqlCommand(migrationTableCheck, connection);
            var migrationResult = await migrationCommand.ExecuteScalarAsync(cancellationToken);

            if (Convert.ToInt32(migrationResult ?? 0) == 1)
            {
                _logger.LogDebug("Migration history table verified");
            }

            // Verify expected migrations (only if the history table exists)
            var migrationTableExists = Convert.ToInt32(migrationResult ?? 0) == 1;
            if (!migrationTableExists)
            {
                _logger.LogDebug("Migration history table not present; skipping migration verification");
            }

            var appliedMigrations = new List<string>();
            if (migrationTableExists)
            {
                var getMigrationsScript = "SELECT MigrationName FROM __SchemaMigrations ORDER BY MigrationID";
                using var getCmd = new MySqlCommand(getMigrationsScript, connection);
                using var reader = await getCmd.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    appliedMigrations.Add(reader.GetString(0));
                }
                await reader.CloseAsync();
            }

            var expectedMigrations = new[]
            {
                "001_UpdateConstructionSitePincodeConstraint",
                "002_AddMaterialReceiptReceivedByPerson",
                "003_AddRemarksToVendorAndSite",
                "004_DropMaterialReceiptNumberAndDate",
                "005_EnsureMaterialReceiptColumns"
            };
            foreach (var expected in expectedMigrations)
            {
                if (appliedMigrations.Contains(expected))
                {
                    _logger.LogDebug("Migration verified: {Migration}", expected);
                }
                else if (migrationTableExists)
                {
                    _logger.LogWarning("Expected migration not found in history: {Migration}", expected);
                }
            }

            // Verify ReceivedByPerson column exists
            var columnCheck = @"
                SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'OPE_MaterialReceipt' AND COLUMN_NAME = 'ReceivedByPerson'";

            using var colCommand = new MySqlCommand(columnCheck, connection);
            var colResult = await colCommand.ExecuteScalarAsync(cancellationToken);

            if (Convert.ToInt32(colResult ?? 0) == 1)
            {
                _logger.LogDebug("ReceivedByPerson column verified");
            }
            else
            {
                _logger.LogWarning("ReceivedByPerson column not found on OPE_MaterialReceipt");
            }

            // Verify CHK_Site_Pincode constraint
            var constraintCheck = @"
                SELECT CONSTRAINT_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
                WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'MST_ConstructionSite'
                  AND CONSTRAINT_NAME = 'CHK_Site_Pincode' AND CONSTRAINT_TYPE = 'CHECK'";

            using var constraintCmd = new MySqlCommand(constraintCheck, connection);
            var constraintResult = await constraintCmd.ExecuteScalarAsync(cancellationToken);

            if (constraintResult != null && constraintResult != DBNull.Value)
            {
                _logger.LogDebug("CHK_Site_Pincode constraint verified");
            }

            // Verify CHK_Vendor_Pincode constraint unchanged
            var vendorConstraintCheck = @"
                SELECT CONSTRAINT_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
                WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'MST_Vendor'
                  AND CONSTRAINT_NAME = 'CHK_Vendor_Pincode' AND CONSTRAINT_TYPE = 'CHECK'";

            using var vendorConstraintCmd = new MySqlCommand(vendorConstraintCheck, connection);
            var vendorConstraintResult = await vendorConstraintCmd.ExecuteScalarAsync(cancellationToken);

            if (vendorConstraintResult != null && vendorConstraintResult != DBNull.Value)
            {
                _logger.LogDebug("CHK_Vendor_Pincode constraint verified");
            }

            _logger.LogInformation("Database readiness verification completed successfully");
        }

        private static string SanitizeDatabaseName(string name)
        {
            var sanitized = new string(name.Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray());
            if (string.IsNullOrEmpty(sanitized))
            {
                throw new ArgumentException("Database name contains no valid characters", nameof(name));
            }
            return sanitized;
        }
    }
}
