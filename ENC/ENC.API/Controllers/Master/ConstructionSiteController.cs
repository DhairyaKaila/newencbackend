using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ENC.API.DTOs.Requests.Master;
using ENC.API.DTOs.Responses.Master;
using ENC.API.DTOs.Common;
using ENC.API.Interfaces.Services;
using ENC.API.Constants;

namespace ENC.API.Controllers.Master
{
    [ApiController]
    [Route("api/construction-sites")]
    [Authorize(Policy = AuthorizationPolicyConstants.AdminOnly)]
    [Produces("application/json")]
    public class ConstructionSiteController : ControllerBase
    {
        private readonly IConstructionSiteService _service;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<ConstructionSiteController> _logger;

        public ConstructionSiteController(IConstructionSiteService service, ICurrentUserService currentUser, ILogger<ConstructionSiteController> logger)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Create a new construction site.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ConstructionSiteResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ConstructionSiteResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<ConstructionSiteResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<ConstructionSiteResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Create([FromBody] CreateConstructionSiteRequest request, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<ConstructionSiteResponse> { Success = false, Message = "Authentication required." });
            }

            _logger.LogInformation("Create construction site request by UserID: {UserId}", _currentUser.UserId);

            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<ConstructionSiteResponse> { Success = false, Message = "Validation failed." });
            }

            var result = await _service.CreateAsync(_currentUser.UserId.Value, request, cancellationToken);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Update an existing construction site.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<ConstructionSiteResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ConstructionSiteResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<ConstructionSiteResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<ConstructionSiteResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateConstructionSiteRequest request, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<ConstructionSiteResponse> { Success = false, Message = "Authentication required." });
            }

            _logger.LogInformation("Update construction site {SiteId} by UserID: {UserId}", id, _currentUser.UserId);

            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<ConstructionSiteResponse> { Success = false, Message = "Validation failed." });
            }

            var result = await _service.UpdateAsync(id, _currentUser.UserId.Value, request, cancellationToken);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Delete a construction site.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<ConstructionSiteResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ConstructionSiteResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<ConstructionSiteResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<ConstructionSiteResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<ConstructionSiteResponse> { Success = false, Message = "Authentication required." });
            }

            _logger.LogInformation("Delete construction site {SiteId} by UserID: {UserId}", id, _currentUser.UserId);

            var result = await _service.DeleteAsync(id, _currentUser.UserId.Value, cancellationToken);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get all construction sites with pagination.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<ConstructionSiteResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<ConstructionSiteResponse>>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<ConstructionSiteResponse>>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<PagedResponse<ConstructionSiteResponse>> { Success = false, Message = "Authentication required." });
            }

            if (pageNumber < 1) pageNumber = 1;

            _logger.LogInformation("Get all construction sites by UserID: {UserId}, Page: {PageNumber}", _currentUser.UserId, pageNumber);

            var result = await _service.GetAllAsync(_currentUser.UserId.Value, pageNumber, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Search construction sites with pagination.
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<ConstructionSiteResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<ConstructionSiteResponse>>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<ConstructionSiteResponse>>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Search([FromQuery] string searchText = "", [FromQuery] int pageNumber = 1, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<PagedResponse<ConstructionSiteResponse>> { Success = false, Message = "Authentication required." });
            }

            if (pageNumber < 1) pageNumber = 1;

            _logger.LogInformation("Search construction sites by UserID: {UserId}, SearchText: {SearchText}, Page: {PageNumber}", _currentUser.UserId, searchText, pageNumber);

            var result = await _service.SearchAsync(_currentUser.UserId.Value, searchText ?? string.Empty, pageNumber, cancellationToken);
            return Ok(result);
        }
    }
}