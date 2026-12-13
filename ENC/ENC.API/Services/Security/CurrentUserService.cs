using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using ENC.API.Interfaces.Services;
using ENC.API.Constants;

namespace ENC.API.Services.Security
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        public int? UserId
        {
            get
            {
                var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdClaim, out var userId))
                {
                    return userId;
                }
                return null;
            }
        }

        public string? Username
        {
            get => _httpContextAccessor.HttpContext?.User?.Identity?.Name;
        }

        public string? Role
        {
            get => _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Role)?.Value;
        }

        public bool IsAuthenticated
        {
            get => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        }

        public bool IsAdmin
        {
            get => IsAuthenticated && string.Equals(Role, RoleConstants.Admin, StringComparison.OrdinalIgnoreCase);
        }
    }
}