using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Security
{
    public class AdminSignUpRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Username can only contain letters, numbers, and underscores.")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Full name is required.")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "Mobile number must be between 10 and 20 digits.")]
        [RegularExpression(@"^\d{10,20}$", ErrorMessage = "Mobile number must contain only digits.")]
        public string Mobile { get; set; } = string.Empty;
    }
}