using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Operations
{
    public class VendorPaymentService : IVendorPaymentService
    {
        private readonly IVendorPaymentRepository _repository;

        public VendorPaymentService(IVendorPaymentRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // Business logic will be added when API requirements are provided
    }
}