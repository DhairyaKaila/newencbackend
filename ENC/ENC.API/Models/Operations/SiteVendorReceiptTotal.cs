namespace ENC.API.Models.Operations
{
    public class SiteVendorReceiptTotal
    {
        public int VendorID { get; set; }
        public string? VendorName { get; set; }
        public int ReceiptCount { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalCount { get; set; }
    }
}
