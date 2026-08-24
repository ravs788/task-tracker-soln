using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using TaskTracker.Api.DTOs;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("health")]
    public class HealthController : ControllerBase
    {
        private readonly HealthCheckService _healthCheckService;

        public HealthController(HealthCheckService healthCheckService)
        {
            _healthCheckService = healthCheckService;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var report = await _healthCheckService.CheckHealthAsync();

            var response = new HealthResponse(
                report.Status.ToString(),
                report.TotalDuration.ToString(),
                report.Entries.ToDictionary(
                    entry => entry.Key,
                    entry => new HealthCheckResponse(
                        entry.Value.Status.ToString(),
                        entry.Value.Description,
                        entry.Value.Duration.ToString())));

            if (report.Status == HealthStatus.Healthy)
                return Ok(response);

            return StatusCode(StatusCodes.Status503ServiceUnavailable, response);
        }
    }
}
