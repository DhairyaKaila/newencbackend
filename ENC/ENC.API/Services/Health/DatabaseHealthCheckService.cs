using System.Data;
using MySqlConnector;
using Microsoft.Extensions.Logging;
using ENC.API.Interfaces.Data;
using ENC.API.Interfaces.Services;
using ENC.API.DTOs.Common;

namespace ENC.API.Services.Health
{
    public class DatabaseHealthCheckService : IDatabaseHealthCheckService
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<DatabaseHealthCheckService> _logger;

        // List of expected tables in the ENC database
        private static readonly string[] ExpectedTables = new[]
        {
            "MST_ConstructionSite",
            "MST_Material",
            "MST_Unit",
            "MST_UserWiseConstructionSite",
            "MST_Vendor",
            "MST_WorkTypes",
            "OPE_Attachment",
            "OPE_ICJ",
            "OPE_MaterialConsumption",
            "OPE_MaterialReceipt",
            "OPE_MaterialTransfer",
            "OPE_VendorPayment",
            "SEC_User"
        };

        // Expected stored procedures
        private static readonly string[] ExpectedStoredProcedures = new[]
        {
            "SP_MST_ConstructionSite_Insert",
            "SP_MST_ConstructionSite_Update",
            "SP_MST_ConstructionSite_Delete",
            "SP_MST_ConstructionSite_SelectAll_WithLimit",
            "SP_MST_ConstructionSite_Search_WithLimit",
            "SP_MST_Material_Insert",
            "SP_MST_Material_Update",
            "SP_MST_Material_Delete",
            "SP_MST_Material_SelectAll_WithLimit",
            "SP_MST_Material_Search_WithLimit",
            "SP_MST_Material_SelectList_WithLimit",
            "SP_MST_Unit_Insert",
            "SP_MST_Unit_Update",
            "SP_MST_Unit_Delete",
            "SP_MST_Unit_SelectAll_WithLimit",
            "SP_MST_Unit_Search_WithLimit",
            "SP_MST_Unit_SelectList_WithLimit",
            "SP_MST_Vendor_Insert",
            "SP_MST_Vendor_Update",
            "SP_MST_Vendor_Delete",
            "SP_MST_Vendor_SelectAll_WithLimit",
            "SP_MST_Vendor_Search_WithLimit",
            "SP_MST_Vendor_SelectList_WithLimit",
            "SP_OPE_MaterialReceipt_Insert",
            "SP_OPE_MaterialReceipt_Update",
            "SP_OPE_MaterialReceipt_Delete",
            "SP_OPE_MaterialReceipt_SelectAll_WithLimit",
            "SP_OPE_MaterialReceipt_Search_WithLimit",
            "SP_OPE_MaterialReceipt_SelectById",
            "SP_OPE_MaterialReceipt_SelectByIds",
            "SP_analysis_sitetotal",
            "SP_analysis_sitevendortotal",
            "SP_analysis_vendorwise",
            "SP_SEC_User_Insert",
            "SP_SEC_User_Login",
            "SP_SEC_User_SelectByUsername"
        };

        // Expected migrations
        private static readonly string[] ExpectedMigrations = new[]
        {
            "001_UpdateConstructionSitePincodeConstraint",
            "002_AddMaterialReceiptReceivedByPerson",
            "003_AddRemarksToVendorAndSite",
            "004_DropMaterialReceiptNumberAndDate",
            "005_EnsureMaterialReceiptColumns"
        };

        public DatabaseHealthCheckService(IDbConnectionFactory connectionFactory, ILogger<DatabaseHealthCheckService> logger)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<DatabaseHealthCheckResult> CheckHealthAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Starting database health check.");

            try
            {
                using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
                
                // Verify we're connected to the ENC database
                var databaseName = connection.Database;
                _logger.LogDebug("Connected to database: {DatabaseName}", databaseName);

                if (!string.Equals(databaseName, "ENC", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("Connected to unexpected database: {DatabaseName}. Expected: ENC", databaseName);
                }

                // Check if all expected tables exist
                var availableTables = await GetExistingTablesAsync(connection, cancellationToken);
                var missingTables = ExpectedTables.Except(availableTables, StringComparer.OrdinalIgnoreCase).ToList();

                // Check stored procedures
                var availableStoredProcedures = await GetExistingStoredProceduresAsync(connection, cancellationToken);
                var missingStoredProcedures = ExpectedStoredProcedures.Except(availableStoredProcedures, StringComparer.OrdinalIgnoreCase).ToList();

                // Check migrations
                var appliedMigrations = await GetAppliedMigrationsAsync(connection, cancellationToken);
                var missingMigrations = ExpectedMigrations.Except(appliedMigrations, StringComparer.OrdinalIgnoreCase).ToList();

                var allSuccess = missingTables.Count == 0 && missingStoredProcedures.Count == 0 && missingMigrations.Count == 0;

                var result = new DatabaseHealthCheckResult
                {
                    Success = allSuccess,
                    Database = databaseName,
                    ExpectedTables = ExpectedTables.Length,
                    AvailableTables = availableTables.Count,
                    MissingTables = missingTables.Count > 0 ? missingTables : null,
                    ExpectedStoredProcedures = ExpectedStoredProcedures.Length,
                    AvailableStoredProcedures = availableStoredProcedures.Count,
                    ExpectedMigrations = ExpectedMigrations.Length,
                    AppliedMigrations = appliedMigrations.Count,
                    InitializationStatus = allSuccess ? "Ready" : "Incomplete"
                };

                if (result.Success)
                {
                    result.Message = "Database initialization completed successfully.";
                    result.Status = "Connected";
                    _logger.LogInformation("Database health check passed. All {Tables} tables, {SPs} stored procedures, {Migrations} migrations verified.", 
                        ExpectedTables.Length, ExpectedStoredProcedures.Length, ExpectedMigrations.Length);
                }
                else
                {
                    var issues = new List<string>();
                    if (missingTables.Count > 0) issues.Add($"Missing {missingTables.Count} table(s): {string.Join(", ", missingTables)}");
                    if (missingStoredProcedures.Count > 0) issues.Add($"Missing {missingStoredProcedures.Count} stored procedure(s): {string.Join(", ", missingStoredProcedures)}");
                    if (missingMigrations.Count > 0) issues.Add($"Missing {missingMigrations.Count} migration(s): {string.Join(", ", missingMigrations)}");
                    
                    result.Message = $"Database initialization incomplete. Issues: {string.Join("; ", issues)}";
                    result.Status = allSuccess ? "Connected" : "Incomplete";
                    _logger.LogWarning("Database health check failed. {Issues}", string.Join("; ", issues));
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database health check failed due to connection error.");
                
                return new DatabaseHealthCheckResult
                {
                    Success = false,
                    Message = "Database connection failed.",
                    Status = "Disconnected",
                    ExpectedTables = ExpectedTables.Length,
                    AvailableTables = 0,
                    ExpectedStoredProcedures = ExpectedStoredProcedures.Length,
                    AvailableStoredProcedures = 0,
                    ExpectedMigrations = ExpectedMigrations.Length,
                    AppliedMigrations = 0,
                    InitializationStatus = "Error"
                };
            }
        }

        private async Task<List<string>> GetExistingTablesAsync(IDbConnection connection, CancellationToken cancellationToken)
        {
            var tables = new List<string>();
            
            const string query = @"
                SELECT TABLE_NAME 
                FROM INFORMATION_SCHEMA.TABLES 
                WHERE TABLE_TYPE = 'BASE TABLE' 
                AND TABLE_SCHEMA = DATABASE()
                ORDER BY TABLE_NAME";

            // Use MySqlCommand directly since our factory returns MySqlConnection
            var sqlConnection = (MySqlConnection)connection;
            using var command = new MySqlCommand(query, sqlConnection);
            command.CommandType = CommandType.Text;

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var tableName = reader.GetString(0);
                // Exclude internal migration history table
                if (!tableName.Equals("__SchemaMigrations", StringComparison.OrdinalIgnoreCase))
                {
                    tables.Add(tableName);
                }
            }

            _logger.LogDebug("Found {Count} business tables in database", tables.Count);
            return tables;
        }

        private async Task<List<string>> GetExistingStoredProceduresAsync(IDbConnection connection, CancellationToken cancellationToken)
        {
            var procedures = new List<string>();
            
            const string query = @"
                SELECT ROUTINE_NAME 
                FROM INFORMATION_SCHEMA.ROUTINES 
                WHERE ROUTINE_SCHEMA = DATABASE() 
                AND ROUTINE_TYPE = 'PROCEDURE'
                ORDER BY ROUTINE_NAME";

            var sqlConnection = (MySqlConnection)connection;
            using var command = new MySqlCommand(query, sqlConnection);
            command.CommandType = CommandType.Text;

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var procName = reader.GetString(0);
                procedures.Add(procName);
            }

            _logger.LogDebug("Found {Count} stored procedures in database", procedures.Count);
            return procedures;
        }

        private async Task<List<string>> GetAppliedMigrationsAsync(IDbConnection connection, CancellationToken cancellationToken)
        {
            var migrations = new List<string>();
            
            const string query = @"
                SELECT MigrationName 
                FROM __SchemaMigrations 
                ORDER BY MigrationID";

            var sqlConnection = (MySqlConnection)connection;
            
            // Check if migration table exists first
            var tableCheckQuery = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM INFORMATION_SCHEMA.TABLES 
                    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = '__SchemaMigrations'
                ) THEN 1 ELSE 0 END";
            
            using var checkCmd = new MySqlCommand(tableCheckQuery, sqlConnection);
            var tableExists = await checkCmd.ExecuteScalarAsync(cancellationToken);
            
            if (tableExists != null && tableExists != DBNull.Value && Convert.ToInt32(tableExists) == 1)
            {
                using var command = new MySqlCommand(query, sqlConnection);
                command.CommandType = CommandType.Text;

                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    var migrationName = reader.GetString(0);
                    migrations.Add(migrationName);
                }
            }

            _logger.LogDebug("Found {Count} applied migrations", migrations.Count);
            return migrations;
        }
    }
}