using System.Security.Claims;

namespace ENC.API.Interfaces.Services
{
    public interface IJwtTokenService
    {
        string GenerateToken(int userId, string username, string role, IEnumerable<Claim>? additionalClaims = null);
        string GenerateToken(int userId, string username, string role, DateTime expiration, IEnumerable<Claim>? additionalClaims = null);
        ClaimsPrincipal? ValidateToken(string token);
        bool TryValidateToken(string token, out ClaimsPrincipal? principal);
    }
}