using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ENC.API.DTOs.Requests.Security;
using ENC.API.DTOs.Responses.Security;
using ENC.API.DTOs.Common;
using ENC.API.Interfaces.Services;
using ENC.API.Constants;

namespace ENC.API.Controllers.Security
{
    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Register a new Admin user (bootstrap registration only - allowed only when no Admin exists).
        /// </summary>
        /// <param name="request">Admin registration details</param>
        /// <returns>Registration result with user information</returns>
        /// <response code="200">Admin registered successfully</response>
        /// <response code="400">Invalid request or registration not allowed</response>
        [HttpPost("signup")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<AdminSignUpResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AdminSignUpResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SignUp([FromBody] AdminSignUpRequest request, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Admin sign up request received for username: {Username}", request.Username);

            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<AdminSignUpResponse>
                {
                    Success = false,
                    Message = "Validation failed.",
                    Data = null
                });
            }

            var result = await _authService.SignUpAsync(request, cancellationToken);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Admin sign in - authenticate with username/email/mobile and password.
        /// </summary>
        /// <param name="request">Login credentials</param>
        /// <returns>JWT access token and user information</returns>
        /// <response code="200">Login successful</response>
        /// <response code="400">Invalid request</response>
        /// <response code="401">Invalid credentials</response>
        [HttpPost("signin")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<AdminSignInResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AdminSignInResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<AdminSignInResponse>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> SignIn([FromBody] AdminSignInRequest request, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Admin sign in request received");

            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<AdminSignInResponse>
                {
                    Success = false,
                    Message = "Validation failed."
                });
            }

            var result = await _authService.SignInAsync(request, cancellationToken);

            if (!result.Success)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get public user profile by username (no authentication required).
        /// </summary>
        /// <param name="username">Username to look up</param>
        /// <returns>User profile information (password is never returned)</returns>
        [HttpGet("user")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetUserByUsername([FromQuery] string username, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return BadRequest(new ApiResponse<UserResponse>
                {
                    Success = false,
                    Message = "Username is required."
                });
            }

            var result = await _authService.GetUserByUsernameAsync(username.Trim(), cancellationToken);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}