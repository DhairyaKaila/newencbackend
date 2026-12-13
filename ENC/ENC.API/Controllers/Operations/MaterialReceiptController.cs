using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ENC.API.DTOs.Requests.Operations;
using ENC.API.DTOs.Responses.Operations;
using ENC.API.DTOs.Common;
using ENC.API.Interfaces.Services;
using ENC.API.Constants;

namespace ENC.API.Controllers.Operations
{
    [ApiController]
    [Route("api/material-receipts")]
    [Authorize(Policy = AuthorizationPolicyConstants.AdminOnly)]
    [Produces("application/json")]
    public class MaterialReceiptController : ControllerBase
    {
        private readonly IMaterialReceiptService _service;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<MaterialReceiptController> _logger;

        public MaterialReceiptController(IMaterialReceiptService service, ICurrentUserService currentUser, ILogger<MaterialReceiptController> logger)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Create a new material receipt.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Create([FromBody] CreateMaterialReceiptRequest request, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<MaterialReceiptResponse> { Success = false, Message = "Authentication required." });
            }

            _logger.LogInformation("Create material receipt request by UserID: {UserId}", _currentUser.UserId);

            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<MaterialReceiptResponse> { Success = false, Message = "Validation failed." });
            }

            var result = await _service.CreateAsync(_currentUser.UserId.Value, request, cancellationToken);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Update an existing material receipt.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMaterialReceiptRequest request, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<MaterialReceiptResponse> { Success = false, Message = "Authentication required." });
            }

            _logger.LogInformation("Update material receipt {ReceiptId} by UserID: {UserId}", id, _currentUser.UserId);

            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<MaterialReceiptResponse> { Success = false, Message = "Validation failed." });
            }

            var result = await _service.UpdateAsync(id, _currentUser.UserId.Value, request, cancellationToken);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Delete a material receipt.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Delete(int id, [FromQuery] int siteId, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<MaterialReceiptResponse> { Success = false, Message = "Authentication required." });
            }

            _logger.LogInformation("Delete material receipt {ReceiptId} by UserID: {UserId}", id, _currentUser.UserId);

            if (siteId <= 0)
            {
                return BadRequest(new ApiResponse<MaterialReceiptResponse> { Success = false, Message = "Site ID is required." });
            }

            var result = await _service.DeleteAsync(id, _currentUser.UserId.Value, siteId, cancellationToken);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get all material receipts for a site with pagination.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<MaterialReceiptResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<MaterialReceiptResponse>>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<MaterialReceiptResponse>>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll([FromQuery] int siteId, [FromQuery] int pageNumber = 1, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<PagedResponse<MaterialReceiptResponse>> { Success = false, Message = "Authentication required." });
            }

            if (siteId <= 0)
            {
                return BadRequest(new ApiResponse<PagedResponse<MaterialReceiptResponse>> { Success = false, Message = "Site ID is required." });
            }

            if (pageNumber < 1) pageNumber = 1;

            _logger.LogInformation("Get all material receipts by UserID: {UserId}, SiteID: {SiteId}, Page: {PageNumber}", _currentUser.UserId, siteId, pageNumber);

            var result = await _service.GetAllAsync(_currentUser.UserId.Value, siteId, pageNumber, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Get a material receipt by ID.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<MaterialReceiptResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<MaterialReceiptResponse> { Success = false, Message = "Authentication required." });
            }

            _logger.LogInformation("Get material receipt {ReceiptId} by UserID: {UserId}", id, _currentUser.UserId);

            var result = await _service.GetByIdAsync(id, _currentUser.UserId.Value, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Search material receipts with pagination.
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<MaterialReceiptResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<MaterialReceiptResponse>>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<MaterialReceiptResponse>>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Search([FromQuery] int siteId, [FromQuery] string searchText = "", [FromQuery] int pageNumber = 1, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<PagedResponse<MaterialReceiptResponse>> { Success = false, Message = "Authentication required." });
            }

            if (siteId <= 0)
            {
                return BadRequest(new ApiResponse<PagedResponse<MaterialReceiptResponse>> { Success = false, Message = "Site ID is required." });
            }

            if (pageNumber < 1) pageNumber = 1;

            _logger.LogInformation("Search material receipts by UserID: {UserId}, SiteID: {SiteId}, SearchText: {SearchText}, Page: {PageNumber}", _currentUser.UserId, siteId, searchText, pageNumber);

            var result = await _service.SearchAsync(_currentUser.UserId.Value, siteId, searchText ?? string.Empty, pageNumber, cancellationToken);
            return Ok(result);
        }
    }
}