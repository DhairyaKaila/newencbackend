using System.Data;
using MySqlConnector;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ENC.API.Configurations;
using ENC.API.Interfaces.Data;

namespace ENC.API.Data.Initialization
{
    public class SqlScriptExecutor
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<SqlScriptExecutor> _logger;
        private readonly DatabaseInitializationOptions _options;

        public SqlScriptExecutor(
            IDbConnectionFactory connectionFactory,
            ILogger<SqlScriptExecutor> logger,
            IOptions<DatabaseInitializationOptions> options)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        }

        public async Task ExecuteScriptAsync(string script, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(script))
            {
                return;
            }

            using var connection = (MySqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);

            var statements = SqlScriptSplitter.Split(script);
            _logger.LogDebug("Executing SQL script ({Count} statements)", statements.Count);

            try
            {
                foreach (var statement in statements)
                {
                    using var command = new MySqlCommand(statement, connection)
                    {
                        CommandType = CommandType.Text,
                        CommandTimeout = _options.CommandTimeoutSeconds
                    };
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }
                _logger.LogDebug("SQL script executed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to execute SQL script: {Error}", ex.Message);
                throw;
            }
        }

        public async Task ExecuteScriptWithBatchesAsync(string script, CancellationToken cancellationToken = default)
        {
            // MySQL scripts are executed as a single multi-statement command;
            // GO batch separators are a SQL Server/SSMS concept and are not used.
            await ExecuteScriptAsync(script, cancellationToken);
        }

        public async Task<T> ExecuteScalarAsync<T>(string script, CancellationToken cancellationToken = default)
        {
            using var connection = (MySqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
            using var command = new MySqlCommand(script, connection);
            command.CommandType = CommandType.Text;
            command.CommandTimeout = _options.CommandTimeoutSeconds;

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                if (result == null || result == DBNull.Value)
                {
                    return default!;
                }
                return (T)Convert.ChangeType(result, typeof(T));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to execute scalar query: {Error}", ex.Message);
                throw;
            }
        }

        public async Task<bool> CheckDatabaseExistsAsync(string databaseName, CancellationToken cancellationToken = default)
        {
            var sanitizedName = SanitizeDatabaseName(databaseName);

            using var connection = (MySqlConnection)await _connectionFactory.CreateServerConnectionAsync(cancellationToken);
            using var command = new MySqlCommand(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = @DatabaseName",
                connection);
            command.Parameters.AddWithValue("@DatabaseName", sanitizedName);

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check database existence: {Error}", ex.Message);
                throw;
            }
        }

        public async Task CreateDatabaseAsync(string databaseName, CancellationToken cancellationToken = default)
        {
            var sanitizedName = SanitizeDatabaseName(databaseName);
            var script = $"CREATE DATABASE IF NOT EXISTS `{sanitizedName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci";

            _logger.LogInformation("Creating database: {DatabaseName}", sanitizedName);

            try
            {
                using var connection = (MySqlConnection)await _connectionFactory.CreateServerConnectionAsync(cancellationToken);
                using var command = new MySqlCommand(script, connection)
                {
                    CommandTimeout = 60
                };
                await command.ExecuteNonQueryAsync(cancellationToken);
                _logger.LogInformation("Database created successfully: {DatabaseName}", sanitizedName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create database {DatabaseName}: {Error}", sanitizedName, ex.Message);
                throw;
            }
        }

        public async Task AcquireLockAsync(string lockName, CancellationToken cancellationToken = default)
        {
            var sanitizedLock = SanitizeLockName(lockName);
            var timeoutSeconds = Math.Max(_options.LockTimeoutSeconds, 1);

            _logger.LogDebug("Acquiring application lock: {LockName}", sanitizedLock);

            try
            {
                using var connection = (MySqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
                using var command = new MySqlCommand("SELECT GET_LOCK(@LockName, @Timeout)", connection);
                command.Parameters.AddWithValue("@LockName", sanitizedLock);
                command.Parameters.AddWithValue("@Timeout", timeoutSeconds);
                command.CommandTimeout = timeoutSeconds + 15;

                var result = await command.ExecuteScalarAsync(cancellationToken);
                if (result == null || result == DBNull.Value || Convert.ToInt32(result) != 1)
                {
                    throw new TimeoutException($"Failed to acquire lock '{sanitizedLock}' within timeout");
                }
                _logger.LogDebug("Application lock acquired: {LockName}", sanitizedLock);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to acquire lock {LockName}: {Error}", sanitizedLock, ex.Message);
                throw;
            }
        }

        public async Task ReleaseLockAsync(string lockName, CancellationToken cancellationToken = default)
        {
            var sanitizedLock = SanitizeLockName(lockName);

            _logger.LogDebug("Releasing application lock: {LockName}", sanitizedLock);

            try
            {
                using var connection = (MySqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
                using var command = new MySqlCommand("SELECT RELEASE_LOCK(@LockName)", connection);
                command.Parameters.AddWithValue("@LockName", sanitizedLock);
                await command.ExecuteScalarAsync(cancellationToken);
                _logger.LogDebug("Application lock released: {LockName}", sanitizedLock);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to release lock {LockName}: {Error}", sanitizedLock, ex.Message);
            }
        }

        private static string SanitizeDatabaseName(string name)
        {
            // Only allow alphanumeric and underscore
            var sanitized = new string(name.Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray());
            if (string.IsNullOrEmpty(sanitized))
            {
                throw new ArgumentException("Database name contains no valid characters", nameof(name));
            }
            return sanitized;
        }

        private static string SanitizeLockName(string name)
        {
            // Only allow alphanumeric and underscore
            return new string(name.Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray());
        }
    }
}
