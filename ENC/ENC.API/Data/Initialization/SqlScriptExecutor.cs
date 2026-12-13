using System.Data;
using Microsoft.Data.SqlClient;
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

            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;
            using var command = new SqlCommand(script, sqlConnection);
            command.CommandType = CommandType.Text;
            command.CommandTimeout = _options.CommandTimeoutSeconds;

            _logger.LogDebug("Executing SQL script ({Length} chars)", script.Length);

            try
            {
                await command.ExecuteNonQueryAsync(cancellationToken);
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
            if (string.IsNullOrWhiteSpace(script))
            {
                return;
            }

            // Split script by GO statements (case-insensitive, at start of line)
            var batches = SplitScriptByGo(script);
            
            _logger.LogDebug("Executing SQL script in {Count} batches", batches.Count);

            foreach (var batch in batches)
            {
                if (string.IsNullOrWhiteSpace(batch))
                {
                    continue;
                }

                await ExecuteScriptAsync(batch, cancellationToken);
            }
        }

        public async Task<T> ExecuteScalarAsync<T>(string script, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;
            using var command = new SqlCommand(script, sqlConnection);
            command.CommandType = CommandType.Text;
            command.CommandTimeout = _options.CommandTimeoutSeconds;

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                if (result == null || result == DBNull.Value)
                {
                    return default!;
                }
                return (T)result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to execute scalar query: {Error}", ex.Message);
                throw;
            }
        }

        public async Task<bool> CheckDatabaseExistsAsync(string databaseName, CancellationToken cancellationToken = default)
        {
            // Use master database connection to check if database exists
            var sanitizedName = SanitizeDatabaseName(databaseName);
            var script = $"SELECT DB_ID('{sanitizedName}')";
            
            try
            {
                var result = await ExecuteScalarAsync<int?>(script, cancellationToken);
                return result.HasValue;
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
            var script = $"CREATE DATABASE [{sanitizedName}]";
            
            _logger.LogInformation("Creating database: {DatabaseName}", sanitizedName);
            
            try
            {
                await ExecuteScriptAsync(script, cancellationToken);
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
            var script = $"EXEC sp_getapplock @Resource = N'{sanitizedLock}', @LockMode = 'Exclusive', @LockTimeout = {_options.LockTimeoutSeconds * 1000}";
            
            _logger.LogDebug("Acquiring application lock: {LockName}", sanitizedLock);
            
            try
            {
                var result = await ExecuteScalarAsync<int>(script, cancellationToken);
                if (result < 0)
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
            var script = $"EXEC sp_releaseapplock @Resource = N'{sanitizedLock}'";
            
            _logger.LogDebug("Releasing application lock: {LockName}", sanitizedLock);
            
            try
            {
                await ExecuteScriptAsync(script, cancellationToken);
                _logger.LogDebug("Application lock released: {LockName}", sanitizedLock);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to release lock {LockName}: {Error}", sanitizedLock, ex.Message);
            }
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