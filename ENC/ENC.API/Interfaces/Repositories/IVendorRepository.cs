using ENC.API.Models.Master;
using ENC.API.DTOs.Common;

namespace ENC.API.Interfaces.Repositories
{
    public interface IVendorRepository
    {
        Task<StoredProcedureResult<int>> InsertAsync(int userId, string vendorName, string contactPerson, string contactNumber, string email, string address, string city, string state, string pincode, string gstNumber, string panNumber, string? remarks, bool isActive, CancellationToken cancellationToken = default);
        Task<StoredProcedureResult<int>> UpdateAsync(int vendorId, int userId, string vendorName, string contactPerson, string contactNumber, string email, string address, string city, string state, string pincode, string gstNumber, string panNumber, string? remarks, bool isActive, CancellationToken cancellationToken = default);
        Task<StoredProcedureResult<int>> DeleteAsync(int vendorId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Vendor>> SelectAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default);
        Task<IEnumerable<Vendor>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default);
        Task<(IEnumerable<DTOs.Common.VendorListItem> Items, int TotalCount)> SelectListAsync(int userId, string? searchText, int pageNumber, CancellationToken cancellationToken = default);
    }
}