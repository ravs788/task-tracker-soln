using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.DTOs;
using TaskTracker.Api.Models;
using TaskTracker.Api.Services;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {

        private readonly TaskService _taskService;

        public TasksController(TaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet(Name = "GetTaskItems")]
        public async Task<IActionResult> GetAll([FromQuery] GetTaskRequest request)
        {
            var tasks = await _taskService.GetAllAsync(request);
            return Ok(tasks.Select(ToResponse).ToList());
        }

        [HttpGet("{id}", Name = "GetTaskItem")]
        public async Task<IActionResult> GetByID(int id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task is null)
                return NotFound();

            return Ok(ToResponse(task));
        }

        [HttpPost(Name = "CreateTaskItem")]
        public async Task<IActionResult> CreateTaskItem(CreateTaskRequest request)
        {
            var task = await _taskService.CreateTaskItemAsync(request);
            return CreatedAtAction(nameof(GetByID), new { id = task.Id }, ToResponse(task));
        }

        [HttpPatch("{id}", Name = "PatchTask")]
        public async Task<IActionResult> PatchTaskById(int id)
        {
            var task = await _taskService.MarkCompletedAsync(id);
            if (task is null)
                return NotFound();

            return Ok(ToResponse(task));
        }

        [HttpDelete("{id}", Name = "DeleteTask")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var deleted = await _taskService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpPut("{id}", Name = "UpdateTask")]
        public async Task<IActionResult> UpdateTaskById(int id, UpdateTaskRequest request)
        {
            var task = await _taskService.UpdateAsync(id, request);
            if (task is null)
                return NotFound();

            return Ok(ToResponse(task));
        }

        private static TaskItemResponse ToResponse(TaskItem task)
        {
            return new TaskItemResponse
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                Priority = task.Priority,
                Status = task.Status,
                CreatedAtUtc = task.CreatedAtUtc,
                CompletedAtUtc = task.CompletedAtUtc
            };
        }
    }
}
