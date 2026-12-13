using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Master
{
    public class UpdateWorkTypeRequest
    {
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string WorkTypeName { get; set; } = string.Empty;

        [StringLength(4000)]
        public string? Description { get; set; }

        public bool? IsActive { get; set; }
    }
}