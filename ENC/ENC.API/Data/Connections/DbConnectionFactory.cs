using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ENC.API.Interfaces.Data;

namespace ENC.API.Data.Connections
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;
        private readonly ILogger<DbConnectionFactory> _logger;

        public DbConnectionFactory(IConfiguration configuration, ILogger<DbConnectionFactory> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");
            
            _logger.LogDebug("Database connection factory initialized.");
        }

        public async Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
        {
            var connection = new SqlConnection(_connectionString);
            
            try
            {
                await connection.OpenAsync(cancellationToken);
                _logger.LogDebug("Database connection opened successfully.");
                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to open database connection.");
                await connection.DisposeAsync();
                throw;
            }
        }

        public string GetConnectionString()
        {
            // Return a sanitized connection string (without sensitive data) for logging/debugging
            var builder = new SqlConnectionStringBuilder(_connectionString);
            return $"Server={builder.DataSource};Database={builder.InitialCatalog};Trusted_Connection={builder.IntegratedSecurity};Encrypt={builder.Encrypt};TrustServerCertificate={builder.TrustServerCertificate}";
        }
    }
}