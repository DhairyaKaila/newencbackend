using System.Threading;

namespace ENC.API.Interfaces.Data
{
    public interface IDatabaseSchemaInitializer
    {
        Task InitializeAsync(CancellationToken cancellationToken = default);
    }
}