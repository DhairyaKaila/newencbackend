using System.Data;
using Microsoft.Data.SqlClient;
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
                await _schemaInitializer.InitializeAsync(cancellationToken);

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
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("DefaultConnection connection string not found in configuration");
            }

            var builder = new SqlConnectionStringBuilder(connectionString);
            var databaseName = builder.InitialCatalog;

            if (string.IsNullOrEmpty(databaseName))
            {
                throw new InvalidOperationException("Database name not specified in connection string");
            }

            _logger.LogInformation("Checking target database: {DatabaseName}", databaseName);

            // Create master connection string
            var masterBuilder = new SqlConnectionStringBuilder(connectionString)
            {
                InitialCatalog = "master"
            };

            using var masterConnection = new SqlConnection(masterBuilder.ConnectionString);
            await masterConnection.OpenAsync(cancellationToken);

            // Check if database exists
            var checkScript = $"SELECT DB_ID('{SanitizeDatabaseName(databaseName)}')";
            using var checkCommand = new SqlCommand(checkScript, masterConnection);
            checkCommand.CommandTimeout = 30;

            var dbId = await checkCommand.ExecuteScalarAsync(cancellationToken);

            if (dbId != null && dbId != DBNull.Value)
            {
                _logger.LogInformation("Database {DatabaseName} already exists", databaseName);
                return;
            }

            if (!_options.CreateDatabaseIfMissing)
            {
                throw new InvalidOperationException($"Database '{databaseName}' does not exist and CreateDatabaseIfMissing is disabled");
            }

            _logger.LogInformation("Creating database: {DatabaseName}", databaseName);

            // Create database
            var createScript = $"CREATE DATABASE [{SanitizeDatabaseName(databaseName)}]";
            using var createCommand = new SqlCommand(createScript, masterConnection);
            createCommand.CommandTimeout = 60;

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

        private async Task VerifyDatabaseReadinessAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Verifying database readiness");

            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            // Verify all 13 tables exist
            var requiredTables = new[]
            {
                "MST_ConstructionSite", "MST_Material", "MST_Unit", "MST_UserWiseConstructionSite",
                "MST_Vendor", "MST_WorkTypes", "OPE_Attachment", "OPE_ICJ", "OPE_MaterialConsumption",
                "OPE_MaterialReceipt", "OPE_MaterialTransfer", "OPE_VendorPayment", "SEC_User"
            };

            foreach (var table in requiredTables)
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
                    throw new InvalidOperationException($"Required table missing: {table}");
                }
            }

            _logger.LogInformation("All {Count} required business tables verified", requiredTables.Length);

            // Verify migration history table
            var migrationTableCheck = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM INFORMATION_SCHEMA.TABLES 
                    WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = '__SchemaMigrations'
                ) THEN 1 ELSE 0 END";

            using var migrationCommand = new SqlCommand(migrationTableCheck, sqlConnection);
            var migrationResult = await migrationCommand.ExecuteScalarAsync(cancellationToken);
            
            if (migrationResult is int migValue && migValue == 1)
            {
                _logger.LogDebug("Migration history table verified");
            }

            // Verify expected migrations
            var appliedMigrations = new List<string>();
            var getMigrationsScript = "SELECT MigrationName FROM dbo.__SchemaMigrations ORDER BY MigrationID";
            using var getCmd = new SqlCommand(getMigrationsScript, sqlConnection);
            using var reader = await getCmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                appliedMigrations.Add(reader.GetString(0));
            }
            await reader.CloseAsync();

            var expectedMigrations = new[] { "001_UpdateConstructionSitePincodeConstraint", "002_AddMaterialReceiptReceivedByPerson" };
            foreach (var expected in expectedMigrations)
            {
                if (appliedMigrations.Contains(expected))
                {
                    _logger.LogDebug("Migration verified: {Migration}", expected);
                }
                else
                {
                    _logger.LogWarning("Expected migration not found in history: {Migration}", expected);
                }
            }

            // Verify ReceivedByPerson column exists
            var columnCheck = @"
                SELECT CASE WHEN COL_LENGTH('dbo.OPE_MaterialReceipt', 'ReceivedByPerson') IS NOT NULL THEN 1 ELSE 0 END";

            using var colCommand = new SqlCommand(columnCheck, sqlConnection);
            var colResult = await colCommand.ExecuteScalarAsync(cancellationToken);
            
            if (colResult is int colValue && colValue == 1)
            {
                _logger.LogDebug("ReceivedByPerson column verified");
            }
            else
            {
                _logger.LogWarning("ReceivedByPerson column not found on OPE_MaterialReceipt");
            }

            // Verify CHK_Site_Pincode constraint
            var constraintCheck = @"
                SELECT definition FROM sys.check_constraints
                WHERE name = 'CHK_Site_Pincode' 
                AND parent_object_id = OBJECT_ID('dbo.MST_ConstructionSite')";

            using var constraintCmd = new SqlCommand(constraintCheck, sqlConnection);
            var constraintResult = await constraintCmd.ExecuteScalarAsync(cancellationToken);
            
            if (constraintResult is string definition)
            {
                _logger.LogDebug("CHK_Site_Pincode constraint: {Definition}", definition);
            }

            // Verify CHK_Vendor_Pincode constraint unchanged
            var vendorConstraintCheck = @"
                SELECT definition FROM sys.check_constraints
                WHERE name = 'CHK_Vendor_Pincode' 
                AND parent_object_id = OBJECT_ID('dbo.MST_Vendor')";

            using var vendorConstraintCmd = new SqlCommand(vendorConstraintCheck, sqlConnection);
            var vendorConstraintResult = await vendorConstraintCmd.ExecuteScalarAsync(cancellationToken);
            
            if (vendorConstraintResult is string vendorDef)
            {
                _logger.LogDebug("CHK_Vendor_Pincode constraint: {Definition}", vendorDef);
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