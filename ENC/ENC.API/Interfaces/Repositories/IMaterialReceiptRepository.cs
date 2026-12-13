using ENC.API.Models.Operations;
using ENC.API.DTOs.Common;

namespace ENC.API.Interfaces.Repositories
{
    public interface IMaterialReceiptRepository
    {
        Task<MaterialReceiptInsertResult> InsertAsync(int userId, string receiptNumber, DateOnly receiptDate, int siteId, int vendorId, int materialId, int unitId, decimal quantity, decimal rate, decimal gst, string? invoiceNumber, DateOnly? invoiceDate, string vehicleNumber, string receivedByPerson, string challanNumber, DateOnly challanDate, string? challanPhoto, string? remarks, CancellationToken cancellationToken = default);
        Task<MaterialReceiptUpdateResult> UpdateAsync(int receiptId, int userId, string receiptNumber, DateOnly receiptDate, int siteId, int vendorId, int materialId, int unitId, decimal quantity, decimal rate, decimal gst, string? invoiceNumber, DateOnly? invoiceDate, string vehicleNumber, string receivedByPerson, string challanNumber, DateOnly challanDate, string? challanPhoto, string? remarks, CancellationToken cancellationToken = default);
        Task<StoredProcedureResult<int>> DeleteAsync(int receiptId, int userId, int siteId, CancellationToken cancellationToken = default);
        Task<MaterialReceipt?> SelectByIdAsync(int receiptId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<MaterialReceipt>> SelectAllAsync(int userId, int siteId, int pageNumber, CancellationToken cancellationToken = default);
        Task<IEnumerable<MaterialReceipt>> SearchAsync(int userId, int siteId, string searchText, int pageNumber, CancellationToken cancellationToken = default);
        Task<StoredProcedureResult<SiteMaterialReceiptTotal>> GetSiteTotalAsync(int userId, int siteId, CancellationToken cancellationToken = default);
        Task<SiteVendorTotalResult> GetSiteVendorTotalAsync(int userId, int siteId, int? materialId, string? searchText, DateOnly? startDate, DateOnly? endDate, int pageNumber, CancellationToken cancellationToken = default);
        Task<StoredProcedureResult<VendorMaterialTotals>> GetVendorMaterialTotalsAsync(int userId, int siteId, int vendorId, DateOnly? startDate, DateOnly? endDate, int? materialId, CancellationToken cancellationToken = default);
    }

    public class MaterialReceiptInsertResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int ReceiptID { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class MaterialReceiptUpdateResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int ReceiptID { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}