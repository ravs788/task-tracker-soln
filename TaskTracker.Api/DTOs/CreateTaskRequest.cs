using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Api.DTOs
{
    public class CreateTaskRequest
    {
        [Required(ErrorMessage = "Title is required")]
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        [Required(ErrorMessage = "Priority is required")]
        [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be either of Low, Medium or High")]
        public string? Priority { get; set; }
    }
}
