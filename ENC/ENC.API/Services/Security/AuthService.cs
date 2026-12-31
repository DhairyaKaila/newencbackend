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

            // Normalize mobile to the last 10 digits (accepts +91..., 91..., or 10-digit)
            var normalizedMobile = NormalizeMobile(request.Mobile);

            // Execute the stored procedure
            int userId;
            try
            {
                userId = await _userRepository.InsertAsync(
                    request.Username,
                    passwordHash,
                    request.FullName,
                    request.Email,
                    normalizedMobile,
                    cancellationToken);
            }
            catch (InvalidOperationException ex)
            {
                // Business-rule failures from the repository (e.g. duplicate username/email/mobile)
                _logger.LogWarning(ex, "Admin sign up rejected for username {Username}: {Reason}", request.Username, ex.Message);
                return new ApiResponse<AdminSignUpResponse>
                {
                    Success = false,
                    Message = ex.Message
                };
            }
            catch (Exception ex)
            {
                // Unexpected failure (DB connectivity, schema, etc.) — log with context
                // (never the password or hash) and let the global handler return a generic 500.
                _logger.LogError(ex, "Admin sign up failed unexpectedly for username {Username}", request.Username);
                throw;
            }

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
                    Mobile = normalizedMobile,
                    Role = RoleConstants.Admin,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                }
            };
        }

        public async Task<ApiResponse<AdminSignInResponse>> SignInAsync(AdminSignInRequest request, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Admin sign in attempt for identifier: {LoginIdentifier}", request.LoginIdentifier);

            // Get user from stored procedure (normalize phone-like identifiers to last 10 digits)
            var user = await _userRepository.LoginAsync(NormalizeLoginIdentifier(request.LoginIdentifier), cancellationToken);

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

        /// <summary>
        /// Normalizes a mobile number to its last 10 digits.
        /// Accepts "+91XXXXXXXXXX", "91XXXXXXXXXX", "XXXXXXXXXX" etc.
        /// </summary>
        private static string NormalizeMobile(string mobile)
        {
            var digits = new string(mobile.Where(char.IsDigit).ToArray());
            return digits.Length > 10 ? digits[^10..] : digits;
        }

        /// <summary>
        /// Normalizes a login identifier only when it looks like a phone number
        /// (digits with an optional leading +). Usernames/emails pass through unchanged.
        /// </summary>
        private static string NormalizeLoginIdentifier(string identifier)
        {
            var trimmed = identifier.Trim();
            var digitCount = trimmed.Count(char.IsDigit);
            if (digitCount >= 10 && trimmed.All(c => char.IsDigit(c) || c == '+'))
            {
                return NormalizeMobile(trimmed);
            }
            return trimmed;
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