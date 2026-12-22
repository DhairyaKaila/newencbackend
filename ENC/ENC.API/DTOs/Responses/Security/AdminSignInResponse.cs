namespace ENC.API.DTOs.Responses.Security
{
    public class AdminSignInResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; }
        public AdminSignInResponseAdminUserInfo User { get; set; } = new();
    }

    public class AdminSignInResponseAdminUserInfo
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
