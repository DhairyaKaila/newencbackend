using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Operations
{
    public class MaterialConsumptionService : IMaterialConsumptionService
    {
        private readonly IMaterialConsumptionRepository _repository;

        public MaterialConsumptionService(IMaterialConsumptionRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // Business logic will be added when API requirements are provided
    }
}