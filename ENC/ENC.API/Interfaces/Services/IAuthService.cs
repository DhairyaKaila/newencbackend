using ENC.API.DTOs.Requests.Security;
using ENC.API.DTOs.Responses.Security;
using ENC.API.DTOs.Common;

namespace ENC.API.Interfaces.Services
{
    public interface IAuthService
    {
        Task<ApiResponse<AdminSignUpResponse>> SignUpAsync(AdminSignUpRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<AdminSignInResponse>> SignInAsync(AdminSignInRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<UserResponse>> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default);
    }
}