using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Security
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // Business logic will be added when API requirements are provided
    }
}