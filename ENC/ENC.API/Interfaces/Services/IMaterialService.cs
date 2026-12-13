using ENC.API.DTOs.Requests.Master;
using ENC.API.DTOs.Responses.Master;
using ENC.API.DTOs.Common;

namespace ENC.API.Interfaces.Services
{
    public interface IMaterialService
    {
        Task<ApiResponse<MaterialResponse>> CreateAsync(int userId, CreateMaterialRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<MaterialResponse>> UpdateAsync(int materialId, int userId, UpdateMaterialRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<MaterialResponse>> DeleteAsync(int materialId, int userId, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<MaterialResponse>>> GetAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<MaterialResponse>>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<MaterialListItem>>> GetListAsync(int userId, string? searchText, int pageNumber, CancellationToken cancellationToken = default);
    }
}