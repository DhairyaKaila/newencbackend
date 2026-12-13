using ENC.API.Interfaces.Data;
using ENC.API.Interfaces.Repositories;
using ENC.API.Models.Master;

namespace ENC.API.Repositories.Master
{
    public class WorkTypeRepository : IWorkTypeRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public WorkTypeRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        // Implementation will be added when API requirements and Stored Procedures are provided
    }
}