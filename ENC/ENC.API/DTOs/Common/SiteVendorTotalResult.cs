using ENC.API.Models.Operations;

namespace ENC.API.DTOs.Common
{
    public class SiteVendorTotalResult : StoredProcedureResult<List<SiteVendorReceiptTotal>>
    {
        public decimal VendorTotalAmount { get; set; }
    }
}
