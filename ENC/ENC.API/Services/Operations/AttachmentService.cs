using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Operations
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IAttachmentRepository _repository;

        public AttachmentService(IAttachmentRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // Business logic will be added when API requirements are provided
    }
}