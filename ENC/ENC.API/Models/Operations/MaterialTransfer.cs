namespace ENC.API.Models.Operations
{
    public class MaterialTransfer
    {
        public int TransferID { get; set; }
        public string TransferNumber { get; set; } = string.Empty;
        public DateOnly TransferDate { get; set; }
        public int FromSiteID { get; set; }
        public int ToSiteID { get; set; }
        public int MaterialID { get; set; }
        public decimal Quantity { get; set; }
        public string? Remarks { get; set; }
        public bool? IsApproved { get; set; }
        public int? ApprovedByUserID { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int? CreatedByUserID { get; set; }
        public int? ModifiedByUserID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}