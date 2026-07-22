using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Api.DTOs
{
    public class GetTaskRequest
    {
        [RegularExpression("^(Todo|In Progress|Completed)$", ErrorMessage = "Status must be either of Todo, In Progress or Completed")]
        public string? Status { get; set; }
        [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be either of Low, Medium or High")]
        public string? Priority { get; set; }
        [RegularExpression("^(id|title|dueDate|priority|createdAtUtc)$", ErrorMessage = "SortBy must be from id, title, dueDate, priority, createdAtUtc only")]
        public string? SortBy { get; set; }
        [RegularExpression("^(asc|desc)$", ErrorMessage = "SortDirection must be from asc, desc only")]
        public string? SortDirection { get; set; }
    }
}