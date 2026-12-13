using ENC.API.DTOs.Common;

namespace ENC.API.Interfaces.Services
{
    public interface IDatabaseHealthCheckService
    {
        Task<DatabaseHealthCheckResult> CheckHealthAsync(CancellationToken cancellationToken = default);
    }
}