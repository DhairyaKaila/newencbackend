using ENC.API.Models.Master;
using ENC.API.DTOs.Common;

namespace ENC.API.Interfaces.Repositories
{
    public interface IMaterialRepository
    {
        Task<StoredProcedureResult<int>> InsertAsync(int userId, string materialName, string? remark, string? category, bool isActive, CancellationToken cancellationToken = default);
        Task<StoredProcedureResult<int>> UpdateAsync(int materialId, int userId, string materialName, string? remark, string? category, bool isActive, CancellationToken cancellationToken = default);
        Task<StoredProcedureResult<int>> DeleteAsync(int materialId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Material>> SelectAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default);
        Task<IEnumerable<Material>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default);
        Task<(IEnumerable<DTOs.Common.MaterialListItem> Items, int TotalCount)> SelectListAsync(int userId, string? searchText, int pageNumber, CancellationToken cancellationToken = default);
    }
}