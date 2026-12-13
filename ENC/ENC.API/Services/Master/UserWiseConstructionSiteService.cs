using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Master
{
    public class UserWiseConstructionSiteService : IUserWiseConstructionSiteService
    {
        private readonly IUserWiseConstructionSiteRepository _repository;

        public UserWiseConstructionSiteService(IUserWiseConstructionSiteRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // Business logic will be added when API requirements are provided
    }
}