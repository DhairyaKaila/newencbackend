using ENC.API.DTOs.Requests.Master;
using ENC.API.DTOs.Responses.Master;
using ENC.API.DTOs.Common;

namespace ENC.API.Interfaces.Services
{
    public interface IVendorService
    {
        Task<ApiResponse<VendorResponse>> CreateAsync(int userId, CreateVendorRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<VendorResponse>> UpdateAsync(int vendorId, int userId, UpdateVendorRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<VendorResponse>> DeleteAsync(int vendorId, int userId, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<VendorResponse>>> GetAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<VendorResponse>>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<VendorListItem>>> GetListAsync(int userId, string? searchText, int pageNumber, CancellationToken cancellationToken = default);
    }
}