namespace ENC.API.DTOs.Responses.Security
{
    public class AdminSignUpResponse
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}