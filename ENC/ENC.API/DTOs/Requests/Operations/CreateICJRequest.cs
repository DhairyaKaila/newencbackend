using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Operations
{
    public class CreateICJRequest
    {
        [Required]
        public DateOnly TransactionDate { get; set; }

        [Required]
        public int SiteID { get; set; }

        [Required]
        public int MaterialID { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string TransactionType { get; set; } = string.Empty;

        [Required]
        public int ReferenceID { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string ReferenceNumber { get; set; } = string.Empty;

        public decimal? InwardQuantity { get; set; }

        public decimal? OutwardQuantity { get; set; }

        [Required]
        public decimal BalanceQuantity { get; set; }

        [StringLength(4000)]
        public string? Remarks { get; set; }
    }
}