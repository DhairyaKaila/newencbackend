namespace ENC.API.DTOs.Responses.Operations
{
    public class SiteMaterialReceiptTotalResponse
    {
        public int SiteID { get; set; }
        public string? SiteName { get; set; }
        public int TotalReceipts { get; set; }
        public int ApprovedReceipts { get; set; }
        public int PendingReceipts { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
