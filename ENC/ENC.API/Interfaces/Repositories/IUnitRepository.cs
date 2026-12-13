using ENC.API.Models.Master;
using ENC.API.DTOs.Common;

namespace ENC.API.Interfaces.Repositories
{
    public interface IUnitRepository
    {
        Task<StoredProcedureResult<int>> InsertAsync(int userId, string unitName, string unitSymbol, string? description, bool isActive, CancellationToken cancellationToken = default);
        Task<StoredProcedureResult<int>> UpdateAsync(int unitId, int userId, string unitName, string unitSymbol, string? description, bool isActive, CancellationToken cancellationToken = default);
        Task<StoredProcedureResult<int>> DeleteAsync(int unitId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Unit>> SelectAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default);
        Task<IEnumerable<Unit>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default);
        Task<(IEnumerable<DTOs.Common.UnitListItem> Items, int TotalCount)> SelectListAsync(int userId, string? searchText, int pageNumber, CancellationToken cancellationToken = default);
    }
}