using System.Text.Json.Serialization;

namespace TaskTracker.Api.DTOs
{
    public record TaskItemResponse(
        [property: JsonPropertyName("id")] int Id,
        [property: JsonPropertyName("title")] string Title,
        [property: JsonPropertyName("description")] string? Description,
        [property: JsonPropertyName("dueDate")] DateTime DueDate,
        [property: JsonPropertyName("priority")] string Priority,
        [property: JsonPropertyName("status")] string Status,
        [property: JsonPropertyName("createdAtUtc")] DateTime CreatedAtUtc,
        [property: JsonPropertyName("completedAtUtc")] DateTime? CompletedAtUtc);
}
