using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Security
{
    public class AdminSignInRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Login identifier is required.")]
        public string LoginIdentifier { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}