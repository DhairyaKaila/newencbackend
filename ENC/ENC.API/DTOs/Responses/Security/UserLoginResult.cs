namespace ENC.API.DTOs.Responses.Security
{
    /// <summary>
    /// Internal result from SP_SEC_User_Login - contains PasswordHash for backend verification only.
    /// NEVER expose this through public API responses.
    /// </summary>
    public class UserLoginResult
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
    }
}