using System.Data;
using System.Security.Cryptography;
using System.Text;
using MySqlConnector;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ENC.API.Configurations;
using ENC.API.Data;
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
                CREATE TABLE IF NOT EXISTS __SchemaMigrations (
                    MigrationID INT AUTO_INCREMENT PRIMARY KEY,
                    MigrationName VARCHAR(255) NOT NULL UNIQUE,
                    Checksum CHAR(64) NOT NULL,
                    AppliedDate DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
                    ExecutionTimeMs BIGINT NULL
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;";

            using var connection = (MySqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

            using var command = new MySqlCommand(script, connection);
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
            using var connection = (MySqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

            var script = "SELECT COUNT(*) FROM __SchemaMigrations WHERE MigrationName = @MigrationName";

            using var command = new MySqlCommand(script, connection);
            command.CommandType = CommandType.Text;
            command.Parameters.AddWithValue("@MigrationName", migrationName);

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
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

            using var connection = (MySqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

            var lockName = $"ENC_Migration_{migrationName}";
            var lockTimeoutSeconds = Math.Max(_options.LockTimeoutSeconds, 60);

            // Acquire a named lock for the duration of the migration
            using (var lockCommand = new MySqlCommand("SELECT GET_LOCK(@LockName, @Timeout)", connection))
            {
                lockCommand.Parameters.AddWithValue("@LockName", lockName);
                lockCommand.Parameters.AddWithValue("@Timeout", lockTimeoutSeconds);
                lockCommand.CommandTimeout = lockTimeoutSeconds + 15;

                var lockResult = await lockCommand.ExecuteScalarAsync(cancellationToken);
                if (lockResult == null || lockResult == DBNull.Value || Convert.ToInt32(lockResult) != 1)
                {
                    throw new TimeoutException($"Failed to acquire migration lock '{lockName}' within timeout");
                }
            }

            try
            {
                // Re-check under the lock: another instance may have applied it while we waited
                if (await IsMigrationAppliedAsync(migrationName, cancellationToken))
                {
                    _logger.LogInformation("Migration already applied by another instance: {MigrationName}", migrationName);
                    return;
                }

                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                // Split into individual statements (CREATE PROCEDURE / CALL / DROP PROCEDURE
                // etc.) and execute each separately. DDL auto-commits in MySQL, so a partial
                // failure is safe to retry: the scripts are idempotent and the migration is
                // only recorded after every statement succeeds.
                var statements = SqlScriptSplitter.Split(script);
                _logger.LogDebug("Migration {MigrationName} split into {Count} statements", migrationName, statements.Count);

                foreach (var statement in statements)
                {
                    using var cmd = new MySqlCommand(statement, connection)
                    {
                        CommandType = CommandType.Text,
                        CommandTimeout = 300
                    };
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                stopwatch.Stop();

                // Record migration in history
                var insertScript = @"
                    INSERT INTO __SchemaMigrations (MigrationName, Checksum, ExecutionTimeMs)
                    VALUES (@MigrationName, @Checksum, @ExecutionTimeMs)";

                using var insertCmd = new MySqlCommand(insertScript, connection);
                insertCmd.CommandType = CommandType.Text;
                insertCmd.Parameters.AddWithValue("@MigrationName", migrationName);
                insertCmd.Parameters.AddWithValue("@Checksum", checksum);
                insertCmd.Parameters.AddWithValue("@ExecutionTimeMs", stopwatch.ElapsedMilliseconds);

                await insertCmd.ExecuteNonQueryAsync(cancellationToken);
            }
            finally
            {
                try
                {
                    using var releaseCmd = new MySqlCommand("SELECT RELEASE_LOCK(@LockName)", connection);
                    releaseCmd.Parameters.AddWithValue("@LockName", lockName);
                    await releaseCmd.ExecuteScalarAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to release migration lock {LockName}", lockName);
                }
            }
        }

        private async Task VerifyMigrationChecksumAsync(string migrationFile, string migrationName, CancellationToken cancellationToken)
        {
            var script = await File.ReadAllTextAsync(migrationFile, cancellationToken);
            var currentChecksum = ComputeChecksum(script);

            using var connection = (MySqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

            var script2 = "SELECT Checksum FROM __SchemaMigrations WHERE MigrationName = @MigrationName";

            using var command = new MySqlCommand(script2, connection);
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
    }
}
