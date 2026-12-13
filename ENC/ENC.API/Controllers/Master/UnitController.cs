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
    [Route("api/units")]
    [Authorize(Policy = AuthorizationPolicyConstants.AdminOnly)]
    [Produces("application/json")]
    public class UnitController : ControllerBase
    {
        private readonly IUnitService _service;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<UnitController> _logger;

        public UnitController(IUnitService service, ICurrentUserService currentUser, ILogger<UnitController> logger)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Create a new unit.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<UnitResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<UnitResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<UnitResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<UnitResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Create([FromBody] CreateUnitRequest request, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<UnitResponse> { Success = false, Message = "Authentication required." });
            }

            _logger.LogInformation("Create unit request by UserID: {UserId}", _currentUser.UserId);

            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<UnitResponse> { Success = false, Message = "Validation failed." });
            }

            var result = await _service.CreateAsync(_currentUser.UserId.Value, request, cancellationToken);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Update an existing unit.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<UnitResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<UnitResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<UnitResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<UnitResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUnitRequest request, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<UnitResponse> { Success = false, Message = "Authentication required." });
            }

            _logger.LogInformation("Update unit {UnitId} by UserID: {UserId}", id, _currentUser.UserId);

            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<UnitResponse> { Success = false, Message = "Validation failed." });
            }

            var result = await _service.UpdateAsync(id, _currentUser.UserId.Value, request, cancellationToken);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Delete a unit.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<UnitResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<UnitResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<UnitResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<UnitResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<UnitResponse> { Success = false, Message = "Authentication required." });
            }

            _logger.LogInformation("Delete unit {UnitId} by UserID: {UserId}", id, _currentUser.UserId);

            var result = await _service.DeleteAsync(id, _currentUser.UserId.Value, cancellationToken);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get all units with pagination.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UnitResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UnitResponse>>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UnitResponse>>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<PagedResponse<UnitResponse>> { Success = false, Message = "Authentication required." });
            }

            if (pageNumber < 1) pageNumber = 1;

            _logger.LogInformation("Get all units by UserID: {UserId}, Page: {PageNumber}", _currentUser.UserId, pageNumber);

            var result = await _service.GetAllAsync(_currentUser.UserId.Value, pageNumber, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Search units with pagination.
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UnitResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UnitResponse>>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UnitResponse>>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Search([FromQuery] string searchText = "", [FromQuery] int pageNumber = 1, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<PagedResponse<UnitResponse>> { Success = false, Message = "Authentication required." });
            }

            if (pageNumber < 1) pageNumber = 1;

            _logger.LogInformation("Search units by UserID: {UserId}, SearchText: {SearchText}, Page: {PageNumber}", _currentUser.UserId, searchText, pageNumber);

            var result = await _service.SearchAsync(_currentUser.UserId.Value, searchText ?? string.Empty, pageNumber, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Get unit list (lightweight) for dropdowns.
        /// </summary>
        [HttpGet("list")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UnitListItem>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UnitListItem>>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UnitListItem>>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetList([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<PagedResponse<UnitListItem>> { Success = false, Message = "Authentication required." });
            }

            if (pageNumber < 1) pageNumber = 1;

            _logger.LogInformation("Get unit list by UserID: {UserId}, SearchText: {SearchText}, Page: {PageNumber}", _currentUser.UserId, searchText, pageNumber);

            var result = await _service.GetListAsync(_currentUser.UserId.Value, searchText, pageNumber, cancellationToken);
            return Ok(result);
        }
    }
}