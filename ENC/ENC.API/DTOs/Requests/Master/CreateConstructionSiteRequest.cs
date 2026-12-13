using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Master
{
    public class CreateConstructionSiteRequest
    {
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string SiteName { get; set; } = string.Empty;

        [Required]
        [StringLength(4000, MinimumLength = 1)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string State { get; set; } = string.Empty;

        [Required]
        [StringLength(10, MinimumLength = 1)]
        [RegularExpression(@"^\d{1,10}$", ErrorMessage = "Pincode must contain 1 to 10 digits.")]
        public string Pincode { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string ContactPerson { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string ContactNumber { get; set; } = string.Empty;

        [StringLength(4000)]
        public string? Remarks { get; set; }

        public bool? IsActive { get; set; } = true;
    }
}