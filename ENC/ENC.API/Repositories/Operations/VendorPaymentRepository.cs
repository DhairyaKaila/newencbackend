using ENC.API.Interfaces.Data;
using ENC.API.Interfaces.Repositories;
using ENC.API.Models.Operations;

namespace ENC.API.Repositories.Operations
{
    public class VendorPaymentRepository : IVendorPaymentRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public VendorPaymentRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        // Implementation will be added when API requirements and Stored Procedures are provided
    }
}