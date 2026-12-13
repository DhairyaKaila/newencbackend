using System.Data;
using ENC.API.Models.Master;
using ENC.API.DTOs.Common;

namespace ENC.API.Interfaces.Repositories
{
    public interface IConstructionSiteRepository
    {
        Task<StoredProcedureResult<int>> InsertAsync(int userId, string siteName, string address, string city, string state, string pincode, string contactPerson, string contactNumber, string? remarks, bool isActive, CancellationToken cancellationToken = default);
        Task<StoredProcedureResult<int>> UpdateAsync(int siteId, int userId, string siteName, string address, string city, string state, string pincode, string contactPerson, string contactNumber, string? remarks, bool isActive, CancellationToken cancellationToken = default);
        Task<StoredProcedureResult<int>> DeleteAsync(int siteId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<ConstructionSite>> SelectAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default);
        Task<IEnumerable<ConstructionSite>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default);
    }
}