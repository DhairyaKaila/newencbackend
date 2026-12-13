using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Operations
{
    public class UpdateVendorPaymentRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string PaymentNumber { get; set; } = string.Empty;

        [Required]
        public DateOnly PaymentDate { get; set; }

        [Required]
        public int VendorID { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string PaymentMode { get; set; } = string.Empty;

        [StringLength(50)]
        public string? ReferenceNumber { get; set; }

        [StringLength(100)]
        public string? BankName { get; set; }

        [StringLength(100)]
        public string? BranchName { get; set; }

        [StringLength(20)]
        public string? AccountNumber { get; set; }

        [StringLength(4000)]
        public string? Remarks { get; set; }

        public bool? IsApproved { get; set; }

        public int? ApprovedByUserID { get; set; }

        public DateTime? ApprovedDate { get; set; }
    }
}