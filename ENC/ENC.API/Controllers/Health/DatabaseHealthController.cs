using Microsoft.AspNetCore.Mvc;
using ENC.API.Interfaces.Services;
using ENC.API.DTOs.Common;

namespace ENC.API.Controllers.Health
{
    [ApiController]
    [Route("api/health")]
    [Produces("application/json")]
    public class DatabaseHealthController : ControllerBase
    {
        private readonly IDatabaseHealthCheckService _healthCheckService;
        private readonly ILogger<DatabaseHealthController> _logger;

        public DatabaseHealthController(
            IDatabaseHealthCheckService healthCheckService, 
            ILogger<DatabaseHealthController> logger)
        {
            _healthCheckService = healthCheckService ?? throw new ArgumentNullException(nameof(healthCheckService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Checks the SQL Server database connectivity and schema integrity.
        /// </summary>
        /// <returns>Database health status including connection status and table verification.</returns>
        /// <response code="200">Database connected successfully with all expected tables present.</response>
        /// <response code="503">Database unavailable or schema incomplete.</response>
        [HttpGet("database")]
        [ProducesResponseType(typeof(DatabaseHealthCheckResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(DatabaseHealthCheckResult), StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> CheckDatabaseHealth(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Database health check endpoint invoked.");

            var result = await _healthCheckService.CheckHealthAsync(cancellationToken);

            if (result.Success)
            {
                _logger.LogInformation("Database health check returned healthy status.");
                return Ok(result);
            }

            _logger.LogWarning("Database health check returned unhealthy status: {Message}", result.Message);
            return StatusCode(StatusCodes.Status503ServiceUnavailable, result);
        }
    }
}