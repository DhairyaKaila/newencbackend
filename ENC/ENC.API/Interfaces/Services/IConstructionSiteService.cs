using ENC.API.DTOs.Requests.Master;
using ENC.API.DTOs.Responses.Master;
using ENC.API.DTOs.Common;

namespace ENC.API.Interfaces.Services
{
    public interface IConstructionSiteService
    {
        Task<ApiResponse<ConstructionSiteResponse>> CreateAsync(int userId, CreateConstructionSiteRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<ConstructionSiteResponse>> UpdateAsync(int siteId, int userId, UpdateConstructionSiteRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<ConstructionSiteResponse>> DeleteAsync(int siteId, int userId, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<ConstructionSiteResponse>>> GetAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<ConstructionSiteResponse>>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default);
    }
}