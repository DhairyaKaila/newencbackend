using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Master
{
    public class WorkTypeService : IWorkTypeService
    {
        private readonly IWorkTypeRepository _repository;

        public WorkTypeService(IWorkTypeRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // Business logic will be added when API requirements are provided
    }
}