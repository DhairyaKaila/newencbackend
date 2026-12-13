namespace ENC.API.DTOs.Responses.Operations
{
    public class MaterialReceiptResponse
    {
        public int ReceiptID { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public DateOnly ReceiptDate { get; set; }
        public int SiteID { get; set; }
        public string? SiteName { get; set; }
        public int VendorID { get; set; }
        public string? VendorName { get; set; }
        public int MaterialID { get; set; }
        public string? MaterialName { get; set; }
        public int UnitID { get; set; }
        public string? UnitName { get; set; }
        public string? UnitSymbol { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal GST { get; set; }
        public decimal Amount { get; set; }
        public string? InvoiceNumber { get; set; }
        public DateOnly? InvoiceDate { get; set; }
        public string? ChallanNumber { get; set; }
        public DateOnly? ChallanDate { get; set; }
        public string? VehicleNumber { get; set; }
        public string? ReceivedByPerson { get; set; }
        public string? ChallanPhoto { get; set; }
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