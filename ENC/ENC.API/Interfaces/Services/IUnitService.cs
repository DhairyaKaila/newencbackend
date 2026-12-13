using ENC.API.DTOs.Requests.Master;
using ENC.API.DTOs.Responses.Master;
using ENC.API.DTOs.Common;

namespace ENC.API.Interfaces.Services
{
    public interface IUnitService
    {
        Task<ApiResponse<UnitResponse>> CreateAsync(int userId, CreateUnitRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<UnitResponse>> UpdateAsync(int unitId, int userId, UpdateUnitRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<UnitResponse>> DeleteAsync(int unitId, int userId, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<UnitResponse>>> GetAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<UnitResponse>>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<UnitListItem>>> GetListAsync(int userId, string? searchText, int pageNumber, CancellationToken cancellationToken = default);
    }
}