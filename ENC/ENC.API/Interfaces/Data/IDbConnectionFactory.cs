using System.Data;

namespace ENC.API.Interfaces.Data
{
    public interface IDbConnectionFactory
    {
        Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
        Task<IDbConnection> CreateServerConnectionAsync(CancellationToken cancellationToken = default);
        string GetConnectionString();
    }
}
