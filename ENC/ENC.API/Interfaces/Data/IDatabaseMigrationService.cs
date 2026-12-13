using System.Threading;

namespace ENC.API.Interfaces.Data
{
    public interface IDatabaseMigrationService
    {
        Task ApplyMigrationsAsync(CancellationToken cancellationToken = default);
    }
}