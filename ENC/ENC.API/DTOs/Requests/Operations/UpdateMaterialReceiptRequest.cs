using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Operations
{
    public class UpdateMaterialReceiptRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string ReceiptNumber { get; set; } = string.Empty;

        [Required]
        public DateOnly ReceiptDate { get; set; }

        [Required]
        public int SiteID { get; set; }

        [Required]
        public int VendorID { get; set; }

        [Required]
        public int MaterialID { get; set; }

        [Required]
        public int UnitID { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public decimal Quantity { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Rate must be greater than zero.")]
        public decimal Rate { get; set; }

        [StringLength(50)]
        public string? InvoiceNumber { get; set; }

        public DateOnly? InvoiceDate { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string ChallanNumber { get; set; } = string.Empty;

        [Required]
        public DateOnly ChallanDate { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string VehicleNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string ReceivedByPerson { get; set; } = string.Empty;

        [StringLength(4000)]
        public string? Remarks { get; set; }

        [StringLength(200)]
        public string? ChallanPhoto { get; set; }

        public bool? IsApproved { get; set; }

        public int? ApprovedByUserID { get; set; }

        public DateTime? ApprovedDate { get; set; }

        [Range(0, 100, ErrorMessage = "GST must be between 0 and 100.")]
        public decimal? GST { get; set; }
    }
}