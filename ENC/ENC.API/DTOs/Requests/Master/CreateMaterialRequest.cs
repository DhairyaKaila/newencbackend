using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Master
{
    public class CreateMaterialRequest
    {
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string MaterialName { get; set; } = string.Empty;

        [StringLength(4000)]
        public string? Remark { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        public bool? IsActive { get; set; } = true;
    }
}