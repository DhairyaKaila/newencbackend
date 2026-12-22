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
        /// Get material receipts by a list of IDs (comma-separated).
        /// </summary>
        [HttpGet("by-ids")]
        [ProducesResponseType(typeof(ApiResponse<List<MaterialReceiptResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<MaterialReceiptResponse>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<List<MaterialReceiptResponse>>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<List<MaterialReceiptResponse>>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetByIds([FromQuery] string ids, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<List<MaterialReceiptResponse>> { Success = false, Message = "Authentication required." });
            }

            var receiptIds = (ids ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => int.TryParse(s, out var id) ? id : 0)
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (receiptIds.Count == 0)
            {
                return BadRequest(new ApiResponse<List<MaterialReceiptResponse>> { Success = false, Message = "At least one valid receipt ID is required." });
            }

            _logger.LogInformation("Get material receipts by IDs by UserID: {UserId}, Count: {Count}", _currentUser.UserId, receiptIds.Count);

            var result = await _service.GetByIdsAsync(_currentUser.UserId.Value, receiptIds, cancellationToken);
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

        /// <summary>
        /// Get material receipt totals for a site (approved + pending).
        /// </summary>
        [HttpGet("analysis/sitetotal")]
        [ProducesResponseType(typeof(ApiResponse<SiteMaterialReceiptTotalResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<SiteMaterialReceiptTotalResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<SiteMaterialReceiptTotalResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<SiteMaterialReceiptTotalResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetSiteTotal([FromQuery] int siteId, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<SiteMaterialReceiptTotalResponse> { Success = false, Message = "Authentication required." });
            }

            if (siteId <= 0)
            {
                return BadRequest(new ApiResponse<SiteMaterialReceiptTotalResponse> { Success = false, Message = "Site ID is required." });
            }

            _logger.LogInformation("Get site material receipt total by UserID: {UserId}, SiteID: {SiteId}", _currentUser.UserId, siteId);

            var result = await _service.GetSiteTotalAsync(_currentUser.UserId.Value, siteId, cancellationToken);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get vendor-wise material receipt totals for a site (15 per page), optionally filtered by material and vendor name search.
        /// </summary>
        [HttpGet("analysis/sitevendortotal")]
        [ProducesResponseType(typeof(ApiResponse<SiteVendorPagedResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<SiteVendorPagedResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<SiteVendorPagedResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<SiteVendorPagedResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetSiteVendorTotal([FromQuery] int siteId, [FromQuery] int? materialId, [FromQuery] string? searchText = "", [FromQuery] DateOnly? startDate = null, [FromQuery] DateOnly? endDate = null, [FromQuery] int pageNumber = 1, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<SiteVendorPagedResponse> { Success = false, Message = "Authentication required." });
            }

            if (siteId <= 0)
            {
                return BadRequest(new ApiResponse<SiteVendorPagedResponse> { Success = false, Message = "Site ID is required." });
            }

            if (pageNumber < 1) pageNumber = 1;

            _logger.LogInformation("Get site vendor receipt totals by UserID: {UserId}, SiteID: {SiteId}, MaterialID: {MaterialId}, SearchText: {SearchText}, StartDate: {StartDate}, EndDate: {EndDate}, Page: {PageNumber}", _currentUser.UserId, siteId, materialId, searchText, startDate, endDate, pageNumber);

            var result = await _service.GetSiteVendorTotalAsync(_currentUser.UserId.Value, siteId, materialId, searchText, startDate, endDate, pageNumber, cancellationToken);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get material-wise totals purchased from a vendor for a site.
        /// </summary>
        [HttpGet("analysis/vendor-materials")]
        [ProducesResponseType(typeof(ApiResponse<VendorMaterialTotalsResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<VendorMaterialTotalsResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<VendorMaterialTotalsResponse>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<VendorMaterialTotalsResponse>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetVendorMaterialTotals([FromQuery] int siteId, [FromQuery] int vendorId, [FromQuery] DateOnly? startDate = null, [FromQuery] DateOnly? endDate = null, [FromQuery] int? materialId = null, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
            {
                return Unauthorized(new ApiResponse<VendorMaterialTotalsResponse> { Success = false, Message = "Authentication required." });
            }

            if (siteId <= 0 || vendorId <= 0)
            {
                return BadRequest(new ApiResponse<VendorMaterialTotalsResponse> { Success = false, Message = "Site ID and Vendor ID are required." });
            }

            _logger.LogInformation("Get vendor material totals by UserID: {UserId}, SiteID: {SiteId}, VendorID: {VendorId}, StartDate: {StartDate}, EndDate: {EndDate}, MaterialID: {MaterialId}", _currentUser.UserId, siteId, vendorId, startDate, endDate, materialId);

            var result = await _service.GetVendorMaterialTotalsAsync(_currentUser.UserId.Value, siteId, vendorId, startDate, endDate, materialId, cancellationToken);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}