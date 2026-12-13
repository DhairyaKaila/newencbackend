using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Master
{
    public class CreateVendorRequest
    {
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string VendorName { get; set; } = string.Empty;

        [StringLength(4000)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? State { get; set; }

        [StringLength(10)]
        public string? Pincode { get; set; }

        [StringLength(15)]
        public string? GSTNumber { get; set; }

        [StringLength(20)]
        public string? PANNumber { get; set; }

        [StringLength(100)]
        public string? ContactPerson { get; set; }

        [StringLength(20)]
        public string? ContactNumber { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(4000)]
        public string? Remarks { get; set; }

        public bool? IsActive { get; set; } = true;
    }
}