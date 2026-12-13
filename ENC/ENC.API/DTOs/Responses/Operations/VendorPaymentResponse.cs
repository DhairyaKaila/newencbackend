namespace ENC.API.DTOs.Responses.Operations
{
    public class VendorPaymentResponse
    {
        public int PaymentID { get; set; }
        public string PaymentNumber { get; set; } = string.Empty;
        public DateOnly PaymentDate { get; set; }
        public int VendorID { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMode { get; set; } = string.Empty;
        public string? ReferenceNumber { get; set; }
        public string? BankName { get; set; }
        public string? BranchName { get; set; }
        public string? AccountNumber { get; set; }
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