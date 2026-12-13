using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Operations
{
    public class MaterialTransferService : IMaterialTransferService
    {
        private readonly IMaterialTransferRepository _repository;

        public MaterialTransferService(IMaterialTransferRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // Business logic will be added when API requirements are provided
    }
}