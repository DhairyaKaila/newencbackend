using ENC.API.DTOs.Requests.Security;
using ENC.API.DTOs.Responses.Security;
using ENC.API.DTOs.Common;
using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;
using ENC.API.Interfaces.Data;
using ENC.API.Models.Security;
using ENC.API.Constants;

namespace ENC.API.Services.Security
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUserRepository userRepository,
            IPasswordService passwordService,
            IJwtTokenService jwtTokenService,
            IDbConnectionFactory connectionFactory,
            ILogger<AuthService> logger)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _passwordService = passwordService ?? throw new ArgumentNullException(nameof(passwordService));
            _jwtTokenService = jwtTokenService ?? throw new ArgumentNullException(nameof(jwtTokenService));
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ApiResponse<AdminSignUpResponse>> SignUpAsync(AdminSignUpRequest request, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Admin sign up attempt for username: {Username}", request.Username);

            // Check if bootstrap registration is allowed (only if no Admin exists)
            var adminExists = await _userRepository.AdminExistsAsync(cancellationToken);
            if (adminExists)
            {
                _logger.LogWarning("Admin sign up rejected: Admin account already exists");
                return new ApiResponse<AdminSignUpResponse>
                {
                    Success = false,
                    Message = "Admin registration is not allowed. An Admin account already exists."
                };
            }

            // Hash the password
            var passwordHash = _passwordService.HashPassword(request.Password);

            // Execute the stored procedure
            var userId = await _userRepository.InsertAsync(
                request.Username,
                passwordHash,
                request.FullName,
                request.Email,
                request.Mobile,
                cancellationToken);

            if (userId <= 0)
            {
                _logger.LogWarning("Admin sign up failed: Stored procedure returned invalid UserID");
                return new ApiResponse<AdminSignUpResponse>
                {
                    Success = false,
                    Message = "Registration failed. Please try again."
                };
            }

            _logger.LogInformation("Admin sign up successful for UserID: {UserId}", userId);

            return new ApiResponse<AdminSignUpResponse>
            {
                Success = true,
                Message = "Admin registered successfully.",
                Data = new AdminSignUpResponse
                {
                    UserID = userId,
                    Username = request.Username,
                    FullName = request.FullName,
                    Email = request.Email,
                    Mobile = request.Mobile,
                    Role = RoleConstants.Admin,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                }
            };
        }

        public async Task<ApiResponse<AdminSignInResponse>> SignInAsync(AdminSignInRequest request, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Admin sign in attempt for identifier: {LoginIdentifier}", request.LoginIdentifier);

            // Get user from stored procedure
            var user = await _userRepository.LoginAsync(request.LoginIdentifier, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("Admin sign in failed: User not found or inactive for identifier: {LoginIdentifier}", request.LoginIdentifier);
                return new ApiResponse<AdminSignInResponse>
                {
                    Success = false,
                    Message = "Invalid credentials."
                };
            }

            // Verify password
            if (!_passwordService.VerifyPassword(request.Password, user.PasswordHash))
            {
                _logger.LogWarning("Admin sign in failed: Invalid password for identifier: {LoginIdentifier}", request.LoginIdentifier);
                return new ApiResponse<AdminSignInResponse>
                {
                    Success = false,
                    Message = "Invalid credentials."
                };
            }

            // Check if user is Admin
            if (!string.Equals(user.Role, RoleConstants.Admin, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Admin sign in failed: User is not Admin. Role: {Role}", user.Role);
                return new ApiResponse<AdminSignInResponse>
                {
                    Success = false,
                    Message = "Invalid credentials."
                };
            }

            // Generate JWT token
            var accessToken = _jwtTokenService.GenerateToken(user.UserID, user.Username, user.Role);

            _logger.LogInformation("Admin sign in successful for UserID: {UserId}", user.UserID);

            return new ApiResponse<AdminSignInResponse>
            {
                Success = true,
                Message = "Login successful.",
                Data = new AdminSignInResponse
                {
                    AccessToken = accessToken,
                    TokenType = "Bearer",
                    ExpiresIn = 3600, // 60 minutes in seconds
                    User = new AdminSignInResponseAdminUserInfo
                    {
                        UserId = user.UserID,
                        Username = user.Username,
                        FullName = user.FullName,
                        Email = user.Email,
                        Mobile = user.Mobile,
                        Role = user.Role,
                        IsActive = user.IsActive,
                        CreatedDate = user.CreatedDate
                    }
                }
            };
        }

        public async Task<ApiResponse<UserResponse>> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByUsernameAsync(username, cancellationToken);

            if (user == null)
            {
                return new ApiResponse<UserResponse>
                {
                    Success = false,
                    Message = "User not found."
                };
            }

            return new ApiResponse<UserResponse>
            {
                Success = true,
                Message = "User retrieved successfully.",
                Data = new UserResponse
                {
                    UserID = user.UserID,
                    Username = user.Username,
                    FullName = user.FullName,
                    Email = user.Email,
                    Mobile = user.Mobile,
                    Role = user.Role,
                    IsActive = user.IsActive,
                    CreatedDate = user.CreatedDate,
                    ModifiedDate = user.ModifiedDate
                }
            };
        }
    }
}