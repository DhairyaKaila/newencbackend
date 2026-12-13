using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Master
{
    public class CreateUnitRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string UnitName { get; set; } = string.Empty;

        [Required]
        [StringLength(10, MinimumLength = 1)]
        public string UnitSymbol { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Description { get; set; }

        public bool? IsActive { get; set; } = true;
    }
}