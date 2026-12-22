using ENC.API.DTOs.Common;

namespace ENC.API.DTOs.Responses.Operations
{
    public class SiteVendorPagedResponse : PagedResponse<SiteVendorReceiptTotalResponse>
    {
        public decimal VendorTotalAmount { get; set; }
    }
}
