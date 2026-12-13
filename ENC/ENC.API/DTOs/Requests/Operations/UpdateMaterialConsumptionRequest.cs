using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Operations
{
    public class UpdateMaterialConsumptionRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string ConsumptionNumber { get; set; } = string.Empty;

        [Required]
        public DateOnly ConsumptionDate { get; set; }

        [Required]
        public int SiteID { get; set; }

        [Required]
        public int MaterialID { get; set; }

        public int? WorkTypeID { get; set; }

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