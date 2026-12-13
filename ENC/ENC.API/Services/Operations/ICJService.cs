using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Operations
{
    public class ICJService : IICJService
    {
        private readonly IICJRepository _repository;

        public ICJService(IICJRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // Business logic will be added when API requirements are provided
    }
}