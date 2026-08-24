namespace TaskTracker.Api.DTOs
{
    public record HealthResponse(
        string Status,
        string TotalDuration,
        IReadOnlyDictionary<string, HealthCheckResponse> Checks);

    public record HealthCheckResponse(
        string Status,
        string? Description,
        string Duration);
}