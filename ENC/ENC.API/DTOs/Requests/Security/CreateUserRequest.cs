using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Security
{
    public class CreateUserRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 10)]
        public string Mobile { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string Role { get; set; } = string.Empty;

        public bool? IsActive { get; set; } = true;
    }
}