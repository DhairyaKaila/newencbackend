using System.Threading;

namespace ENC.API.Interfaces.Data
{
    public interface IDatabaseInitializer
    {
        Task InitializeAsync(CancellationToken cancellationToken = default);
    }
}