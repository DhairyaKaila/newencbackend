using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ENC.API.Configurations;
using ENC.API.Interfaces.Data;

namespace ENC.API.Data.Initialization
{
    public class DatabaseMigrationService : IDatabaseMigrationService
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<DatabaseMigrationService> _logger;
        private readonly DatabaseInitializationOptions _options;
        private readonly string _migrationsPath;
        private readonly IWebHostEnvironment _environment;

        public DatabaseMigrationService(
            IDbConnectionFactory connectionFactory,
            ILogger<DatabaseMigrationService> logger,
            IOptions<DatabaseInitializationOptions> options,
            IWebHostEnvironment environment)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
            _environment = environment ?? throw new ArgumentNullException(nameof(environment));
            _migrationsPath = Path.Combine(_environment.ContentRootPath, "Database", "Migrations");
        }

        public async Task ApplyMigrationsAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Starting database migration process");

            // Ensure migration history table exists
            await EnsureMigrationHistoryTableAsync(cancellationToken);

            // Get list of migration files
            var migrationFiles = GetMigrationFiles();
            _logger.LogInformation("Found {Count} migration files", migrationFiles.Count);

            if (migrationFiles.Count == 0)
            {
                _logger.LogInformation("No migration files found, skipping migration step");
                return;
            }

            // Apply each migration in order
            foreach (var migrationFile in migrationFiles)
            {
                var migrationName = Path.GetFileNameWithoutExtension(migrationFile);
                
                if (await IsMigrationAppliedAsync(migrationName, cancellationToken))
                {
                    // Verify checksum matches
                    await VerifyMigrationChecksumAsync(migrationFile, migrationName, cancellationToken);
                    _logger.LogInformation("Migration already applied: {MigrationName}", migrationName);
                    continue;
                }

                _logger.LogInformation("Applying migration: {MigrationName}", migrationName);
                await ApplyMigrationAsync(migrationFile, migrationName, cancellationToken);
                _logger.LogInformation("Migration applied successfully: {MigrationName}", migrationName);
            }

            _logger.LogInformation("Database migration process completed");
        }

        private async Task EnsureMigrationHistoryTableAsync(CancellationToken cancellationToken)
        {
            var script = @"
                IF NOT EXISTS (
                    SELECT 1 FROM INFORMATION_SCHEMA.TABLES 
                    WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = '__SchemaMigrations'
                )
                BEGIN
                    CREATE TABLE dbo.__SchemaMigrations (
                        MigrationID INT IDENTITY(1,1) PRIMARY KEY,
                        MigrationName NVARCHAR(255) NOT NULL UNIQUE,
                        Checksum CHAR(64) NOT NULL,
                        AppliedDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
                        ExecutionTimeMs BIGINT NULL
                    );
                END";

            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand(script, sqlConnection);
            command.CommandType = CommandType.Text;
            command.CommandTimeout = 30;

            try
            {
                await command.ExecuteNonQueryAsync(cancellationToken);
                _logger.LogDebug("Migration history table ensured");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create migration history table: {Error}", ex.Message);
                throw;
            }
        }

        private List<string> GetMigrationFiles()
        {
            if (!Directory.Exists(_migrationsPath))
            {
                _logger.LogWarning("Migrations directory not found: {Path}", _migrationsPath);
                return new List<string>();
            }

            var files = Directory.GetFiles(_migrationsPath, "*.sql", SearchOption.TopDirectoryOnly)
                .OrderBy(f => Path.GetFileName(f))
                .ToList();

            return files;
        }

        private async Task<bool> IsMigrationAppliedAsync(string migrationName, CancellationToken cancellationToken)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            var script = "SELECT COUNT(*) FROM dbo.__SchemaMigrations WHERE MigrationName = @MigrationName";

            using var command = new SqlCommand(script, sqlConnection);
            command.CommandType = CommandType.Text;
            command.Parameters.AddWithValue("@MigrationName", migrationName);

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                return result is int count && count > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check migration status: {Error}", ex.Message);
                throw;
            }
        }

        private async Task ApplyMigrationAsync(string migrationFile, string migrationName, CancellationToken cancellationToken)
        {
            var script = await File.ReadAllTextAsync(migrationFile, cancellationToken);
            var checksum = ComputeChecksum(script);

            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            // Use explicit transaction for the entire migration including lock
            using var transaction = (SqlTransaction)await sqlConnection.BeginTransactionAsync(cancellationToken);

            try
            {
                // Acquire application lock within the transaction
                using var lockCommand = new SqlCommand(
                    "EXEC sp_getapplock @Resource = N'ENC_Migration', @LockMode = 'Exclusive', @LockTimeout = 60000", 
                    sqlConnection, transaction);
                lockCommand.CommandType = CommandType.Text;
                lockCommand.CommandTimeout = 65;

                await lockCommand.ExecuteNonQueryAsync(cancellationToken);

                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                // Execute migration script
                var batches = SplitScriptByGo(script);
                foreach (var batch in batches)
                {
                    if (string.IsNullOrWhiteSpace(batch)) continue;

                    using var cmd = new SqlCommand(batch, sqlConnection, transaction);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 120;
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                stopwatch.Stop();

                // Record migration in history
                var insertScript = @"
                    INSERT INTO dbo.__SchemaMigrations (MigrationName, Checksum, ExecutionTimeMs)
                    VALUES (@MigrationName, @Checksum, @ExecutionTimeMs)";

                using var insertCmd = new SqlCommand(insertScript, sqlConnection, transaction);
                insertCmd.CommandType = CommandType.Text;
                insertCmd.Parameters.AddWithValue("@MigrationName", migrationName);
                insertCmd.Parameters.AddWithValue("@Checksum", checksum);
                insertCmd.Parameters.AddWithValue("@ExecutionTimeMs", stopwatch.ElapsedMilliseconds);

                await insertCmd.ExecuteNonQueryAsync(cancellationToken);

                // Commit transaction (this will also release the app lock)
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                // Rollback on any error
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        private async Task VerifyMigrationChecksumAsync(string migrationFile, string migrationName, CancellationToken cancellationToken)
        {
            var script = await File.ReadAllTextAsync(migrationFile, cancellationToken);
            var currentChecksum = ComputeChecksum(script);

            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            var script2 = "SELECT Checksum FROM dbo.__SchemaMigrations WHERE MigrationName = @MigrationName";

            using var command = new SqlCommand(script2, sqlConnection);
            command.CommandType = CommandType.Text;
            command.Parameters.AddWithValue("@MigrationName", migrationName);

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                if (result is string storedChecksum && !string.Equals(storedChecksum, currentChecksum, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogError("Migration checksum mismatch for {MigrationName}. Stored: {Stored}, Current: {Current}", 
                        migrationName, storedChecksum, currentChecksum);
                    throw new InvalidOperationException(
                        $"Migration '{migrationName}' has been modified after being applied. " +
                        "Please do not modify already applied migrations. Create a new migration instead.");
                }
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to verify migration checksum: {Error}", ex.Message);
                throw;
            }
        }

        private static string ComputeChecksum(string content)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(content);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToHexString(hash);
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