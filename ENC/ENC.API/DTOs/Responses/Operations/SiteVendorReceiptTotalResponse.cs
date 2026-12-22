namespace ENC.API.DTOs.Responses.Operations
{
    public class SiteVendorReceiptTotalResponse
    {
        public int VendorID { get; set; }
        public string? VendorName { get; set; }
        public int ReceiptCount { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
