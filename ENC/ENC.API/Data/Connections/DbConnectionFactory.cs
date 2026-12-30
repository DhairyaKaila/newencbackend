using System.Data;
using MySqlConnector;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ENC.API.Interfaces.Data;

namespace ENC.API.Data.Connections
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly MySqlConnectionStringBuilder _builder;
        private readonly ILogger<DbConnectionFactory> _logger;

        public DbConnectionFactory(
            IConfiguration configuration,
            ILogger<DbConnectionFactory> logger)
        {
            _logger = logger
                ?? throw new ArgumentNullException(nameof(logger));

            _builder = ResolveConnectionStringBuilder(configuration);

            _logger.LogInformation(
                "MySQL connection factory initialized. Provider=MySqlConnector; Server={Server}; Port={Port}; Database={Database}",
                _builder.Server, _builder.Port, _builder.Database);
        }

        private static MySqlConnectionStringBuilder ResolveConnectionStringBuilder(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MySqlConnection");

            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                var builder = new MySqlConnectionStringBuilder(connectionString)
                {
                    // Required so @variables inside stored-procedure script text
                    // (e.g. SET @Offset = ...) are passed through, not treated
                    // as command parameters.
                    AllowUserVariables = true
                };
                return builder;
            }

            var host = Environment.GetEnvironmentVariable("DB_HOST");
            var port = Environment.GetEnvironmentVariable("DB_PORT");
            var name = Environment.GetEnvironmentVariable("DB_NAME");
            var user = Environment.GetEnvironmentVariable("DB_USER");
            var password = Environment.GetEnvironmentVariable("DB_PASSWORD");

            if (!string.IsNullOrWhiteSpace(host)
                && !string.IsNullOrWhiteSpace(name)
                && !string.IsNullOrWhiteSpace(user))
            {
                return new MySqlConnectionStringBuilder
                {
                    Server = host,
                    Port = uint.TryParse(port, out var parsedPort) ? parsedPort : 3306,
                    Database = name,
                    UserID = user,
                    Password = password,
                    SslMode = MySqlSslMode.Preferred,
                    AllowUserVariables = true
                };
            }

            throw new InvalidOperationException(
                "MySQL connection string not configured. Set 'ConnectionStrings:MySqlConnection' " +
                "(environment variable ConnectionStrings__MySqlConnection) or the DB_HOST, DB_PORT, " +
                "DB_NAME, DB_USER and DB_PASSWORD environment variables.");
        }

        public async Task<IDbConnection> CreateConnectionAsync(
            CancellationToken cancellationToken = default)
        {
            var connection = new MySqlConnection(_builder.ConnectionString);

            try
            {
                await connection.OpenAsync(cancellationToken);

                _logger.LogDebug("MySQL connection opened successfully. Database={Database}", _builder.Database);

                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to open MySQL connection.");

                await connection.DisposeAsync();

                throw;
            }
        }

        public async Task<IDbConnection> CreateServerConnectionAsync(
            CancellationToken cancellationToken = default)
        {
            var builder = new MySqlConnectionStringBuilder(_builder.ConnectionString)
            {
                Database = string.Empty
            };

            var connection = new MySqlConnection(builder.ConnectionString);

            try
            {
                await connection.OpenAsync(cancellationToken);

                _logger.LogDebug("MySQL server connection opened successfully. Server={Server}", builder.Server);

                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to open MySQL server connection.");

                await connection.DisposeAsync();

                throw;
            }
        }

        public string GetConnectionString()
        {
            // Return connection details without sensitive data
            return $"Server={_builder.Server};" +
                   $"Port={_builder.Port};" +
                   $"Database={_builder.Database};";
        }
    }
}
