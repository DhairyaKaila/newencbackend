using System.Threading;

namespace ENC.API.Interfaces.Data
{
    public interface IStoredProcedureDeploymentService
    {
        Task DeployAsync(CancellationToken cancellationToken = default);
    }
}