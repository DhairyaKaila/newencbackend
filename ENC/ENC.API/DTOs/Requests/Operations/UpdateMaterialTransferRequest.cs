using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Operations
{
    public class UpdateMaterialTransferRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string TransferNumber { get; set; } = string.Empty;

        [Required]
        public DateOnly TransferDate { get; set; }

        [Required]
        public int FromSiteID { get; set; }

        [Required]
        public int ToSiteID { get; set; }

        [Required]
        public int MaterialID { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public decimal Quantity { get; set; }

        [StringLength(4000)]
        public string? Remarks { get; set; }

        public bool? IsApproved { get; set; }

        public int? ApprovedByUserID { get; set; }

        public DateTime? ApprovedDate { get; set; }
    }
}