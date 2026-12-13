using ENC.API.Interfaces.Data;
using ENC.API.Interfaces.Repositories;
using ENC.API.Models.Master;

namespace ENC.API.Repositories.Master
{
    public class UserWiseConstructionSiteRepository : IUserWiseConstructionSiteRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UserWiseConstructionSiteRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        // Implementation will be added when API requirements and Stored Procedures are provided
    }
}