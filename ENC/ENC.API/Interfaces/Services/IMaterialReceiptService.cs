using ENC.API.DTOs.Requests.Operations;
using ENC.API.DTOs.Responses.Operations;
using ENC.API.DTOs.Common;

namespace ENC.API.Interfaces.Services
{
    public interface IMaterialReceiptService
    {
        Task<ApiResponse<MaterialReceiptResponse>> CreateAsync(int userId, CreateMaterialReceiptRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<MaterialReceiptResponse>> UpdateAsync(int receiptId, int userId, UpdateMaterialReceiptRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<MaterialReceiptResponse>> DeleteAsync(int receiptId, int userId, int siteId, CancellationToken cancellationToken = default);
        Task<ApiResponse<MaterialReceiptResponse>> GetByIdAsync(int receiptId, int userId, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<MaterialReceiptResponse>>> GetByIdsAsync(int userId, IEnumerable<int> receiptIds, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<MaterialReceiptResponse>>> GetAllAsync(int userId, int siteId, int pageNumber, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<MaterialReceiptResponse>>> SearchAsync(int userId, int siteId, string searchText, int pageNumber, CancellationToken cancellationToken = default);
        Task<ApiResponse<SiteMaterialReceiptTotalResponse>> GetSiteTotalAsync(int userId, int siteId, CancellationToken cancellationToken = default);
        Task<ApiResponse<SiteVendorPagedResponse>> GetSiteVendorTotalAsync(int userId, int siteId, int? materialId, string? searchText, DateOnly? startDate, DateOnly? endDate, int pageNumber, CancellationToken cancellationToken = default);
        Task<ApiResponse<VendorMaterialTotalsResponse>> GetVendorMaterialTotalsAsync(int userId, int siteId, int vendorId, DateOnly? startDate, DateOnly? endDate, int? materialId, CancellationToken cancellationToken = default);
    }
}