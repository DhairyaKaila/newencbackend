using ENC.API.Models.Security;

namespace ENC.API.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<int> InsertAsync(string username, string passwordHash, string fullName, string email, string mobile, CancellationToken cancellationToken = default);
        Task<User?> LoginAsync(string loginIdentifier, CancellationToken cancellationToken = default);
        Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
        Task<bool> AdminExistsAsync(CancellationToken cancellationToken = default);
    }
}