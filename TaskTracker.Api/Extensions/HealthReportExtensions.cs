using Microsoft.Extensions.Diagnostics.HealthChecks;
using TaskTracker.Api.DTOs;

namespace TaskTracker.Api.Extensions
{
    public static class HealthReportExtensions
    {
        public static HealthResponse ToResponse(this HealthReport report)
        {
            return new HealthResponse(
                report.Status.ToString(),
                report.TotalDuration.ToString(),
                report.Entries.ToDictionary(
                    entry => entry.Key,
                    entry => new HealthCheckResponse(
                        entry.Value.Status.ToString(),
                        entry.Value.Description,
                        entry.Value.Duration.ToString())));
        }
    }
}
