namespace ENC.API.DTOs.Responses.Operations
{
    public class ICJResponse
    {
        public int ICJID { get; set; }
        public DateOnly TransactionDate { get; set; }
        public int SiteID { get; set; }
        public int MaterialID { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public int ReferenceID { get; set; }
        public string ReferenceNumber { get; set; } = string.Empty;
        public decimal? InwardQuantity { get; set; }
        public decimal? OutwardQuantity { get; set; }
        public decimal BalanceQuantity { get; set; }
        public string? Remarks { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}