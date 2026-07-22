using System.ComponentModel.DataAnnotations;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Controllers;
using TaskTracker.Api.Data;
using TaskTracker.Api.DTOs;
using TaskTracker.Api.Models;
using TaskTracker.Api.Services;

namespace TaskTracker.Api.Tests.Unit.Tests
{
    public class TasksControllerTests : IDisposable
    {
        private readonly TasksController _controller;
        private readonly SqliteConnection _connection;
        private readonly TaskTrackerDataContext _dataContext;

        public TasksControllerTests()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<TaskTrackerDataContext>()
                .UseSqlite(_connection)
                .Options;

            _dataContext = new TaskTrackerDataContext(options);
            _dataContext.Database.EnsureCreated();
            SeedTasks();

            var taskService = new TaskService(_dataContext);
            _controller = new TasksController(taskService);
        }

        public void Dispose()
        {
            _dataContext.Dispose();
            _connection.Dispose();
        }

        private void SeedTasks()
        {
            _dataContext.taskItems.AddRange(
                new TaskItem
                {
                    Id = 1,
                    Title = "Create a new Get API",
                    Description = "Creating a new Get API for the Task Item to list all elements",
                    DueDate = DateTime.UtcNow,
                    Priority = "High",
                    Status = "In Progress",
                    CreatedAtUtc = DateTime.UtcNow
                },
                new TaskItem
                {
                    Id = 2,
                    Title = "Create a new Post API",
                    Description = "Creating a new Post API for creating a new Task Item",
                    DueDate = DateTime.UtcNow,
                    Priority = "Medium",
                    Status = "In Progress",
                    CreatedAtUtc = DateTime.UtcNow
                });

            _dataContext.SaveChanges();
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithTasks()
        {
            var result = await _controller.GetAll(new GetTaskRequest());
            var okResult = Assert.IsType<OkObjectResult>(result);
            var tasks = Assert.IsAssignableFrom<List<TaskItemResponse>>(okResult.Value);

            Assert.NotEmpty(tasks);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithFilteredTasks()
        {
            var result = await _controller.GetAll(new GetTaskRequest
            {
                Priority = "High"
            });

            var okResult = Assert.IsType<OkObjectResult>(result);
            var tasks = Assert.IsAssignableFrom<List<TaskItemResponse>>(okResult.Value);

            Assert.Single(tasks);
            Assert.All(tasks, task => Assert.Equal("High", task.Priority));
        }

        [Fact]
        public async Task GetById_RetunsOkForExistingTask()
        {
            var result = await _controller.GetByID(1);
            var okResult = Assert.IsType<OkObjectResult>(result);
            var task = Assert.IsType<TaskItemResponse>(okResult.Value);

            Assert.Equal(1, task.Id);
        }

        [Fact]
        public async Task DeleteTask_ReturnsNoContent_WhenTaskExists()
        {
            var result = await _controller.DeleteTask(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenTaskDoesNotExist()
        {
            var result = await _controller.GetByID(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task CreateTaskItem_ReturnsCreatedTaskWithAssignedFields()
        {
            var newTask = new CreateTaskRequest
            {
                Title = "Write tests",
                Description = "Add more controller tests",
                DueDate = new DateTime(2026, 7, 20),
                Priority = "Low"
            };

            var result = await _controller.CreateTaskItem(newTask);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var createdTask = Assert.IsType<TaskItemResponse>(createdResult.Value);

            Assert.Equal(nameof(TasksController.GetByID), createdResult.ActionName);
            Assert.Equal(3, createdTask.Id);
            Assert.Equal("Todo", createdTask.Status);
            Assert.NotEqual(default, createdTask.CreatedAtUtc);
            Assert.Null(createdTask.CompletedAtUtc);
        }

        [Fact]
        public async Task PatchTaskById_ReturnsOkAndMarksTaskCompleted()
        {
            var result = await _controller.PatchTaskById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var task = Assert.IsType<TaskItemResponse>(okResult.Value);

            Assert.Equal("Completed", task.Status);
            Assert.NotNull(task.CompletedAtUtc);
        }

        [Fact]
        public async Task PatchTaskById_ReturnsNotFound_WhenTaskDoesNotExist()
        {
            var result = await _controller.PatchTaskById(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteTask_ReturnsNotFound_WhenTaskDoesNotExist()
        {
            var result = await _controller.DeleteTask(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task UpdateTaskById_ReturnsOkAndUpdatesTask()
        {
            var updatedTask = new UpdateTaskRequest
            {
                Title = "Updated title",
                Description = "Updated description",
                DueDate = new DateTime(2026, 7, 25),
                Priority = "High"
            };

            var result = await _controller.UpdateTaskById(1, updatedTask);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var task = Assert.IsType<TaskItemResponse>(okResult.Value);

            Assert.Equal("Updated title", task.Title);
            Assert.Equal("Updated description", task.Description);
            Assert.Equal(new DateTime(2026, 7, 25), task.DueDate);
            Assert.Equal("High", task.Priority);
        }

        [Fact]
        public async Task UpdateTaskById_ReturnsNotFound_WhenTaskDoesNotExist()
        {
            var updatedTask = new UpdateTaskRequest
            {
                Title = "Updated title",
                Priority = "Medium"
            };

            var result = await _controller.UpdateTaskById(999, updatedTask);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void CreateTaskRequest_IsInvalid_WhenTitleIsMissing()
        {
            var request = new CreateTaskRequest
            {
                Priority = "Low"
            };

            var validationResults = ValidateModel(request);

            Assert.Contains(validationResults, x => x.ErrorMessage == "Title is required");
        }

        [Fact]
        public void CreateTaskRequest_IsInvalid_WhenPriorityIsOutsideAllowedValues()
        {
            var request = new CreateTaskRequest
            {
                Title = "Learn testing",
                Priority = "Urgent"
            };

            var validationResults = ValidateModel(request);

            Assert.Contains(validationResults, x => x.ErrorMessage == "Priority must be either of Low, Medium or High");
        }

        [Fact]
        public void UpdateTaskRequest_IsInvalid_WhenTitleIsMissing()
        {
            var request = new UpdateTaskRequest
            {
                Priority = "Low"
            };

            var validationResults = ValidateModel(request);

            Assert.Contains(validationResults, x => x.ErrorMessage == "Title is required");
        }

        [Fact]
        public void UpdateTaskRequest_IsInvalid_WhenPriorityIsOutsideAllowedValues()
        {
            var request = new UpdateTaskRequest
            {
                Title = "Learn testing",
                Priority = "Urgent"
            };

            var validationResults = ValidateModel(request);

            Assert.Contains(validationResults, x => x.ErrorMessage == "Priority must be either of Low, Medium or High");
        }

        [Fact]
        public void GetTaskRequest_IsInvalid_WhenStatusIsOutsideAllowedValues()
        {
            var request = new GetTaskRequest
            {
                Status = "Blocked"
            };

            var validationResults = ValidateModel(request);

            Assert.Contains(validationResults, x => x.ErrorMessage == "Status must be either of Todo, In Progress or Completed");
        }

        [Fact]
        public void GetTaskRequest_IsValid_WhenStatusIsAllowed()
        {
            var request = new GetTaskRequest
            {
                Status = "Completed"
            };

            var validationResults = ValidateModel(request);

            Assert.DoesNotContain(validationResults, x => x.ErrorMessage == "Status must be either of Todo, In Progress or Completed");
        }

        [Theory]
        [InlineData("Urgent", "Priority must be either of Low, Medium or High")]
        public void GetTaskRequest_IsInvalid_WhenPriorityIsOutsideAllowedValues(string priority, string expectedErrorMessage)
        {
            var request = new GetTaskRequest
            {
                Priority = priority
            };

            var validationResults = ValidateModel(request);

            Assert.Contains(validationResults, x => x.ErrorMessage == expectedErrorMessage);
        }

        [Theory]
        [InlineData("description", "SortBy must be from id, title, dueDate, priority, createdAtUtc only")]
        [InlineData("completedAtUtc", "SortBy must be from id, title, dueDate, priority, createdAtUtc only")]
        public void GetTaskRequest_IsInvalid_WhenSortByIsOutsideAllowedValues(string sortBy, string expectedErrorMessage)
        {
            var request = new GetTaskRequest
            {
                SortBy = sortBy
            };

            var validationResults = ValidateModel(request);

            Assert.Contains(validationResults, x => x.ErrorMessage == expectedErrorMessage);
        }

        [Theory]
        [InlineData("ascending", "SortDirection must be from asc, desc only")]
        [InlineData("sideways", "SortDirection must be from asc, desc only")]
        public void GetTaskRequest_IsInvalid_WhenSortDirectionIsOutsideAllowedValues(string sortDirection, string expectedErrorMessage)
        {
            var request = new GetTaskRequest
            {
                SortDirection = sortDirection
            };

            var validationResults = ValidateModel(request);

            Assert.Contains(validationResults, x => x.ErrorMessage == expectedErrorMessage);
        }

        private static List<ValidationResult> ValidateModel(object model)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(model);

            Validator.TryValidateObject(model, validationContext, validationResults, true);

            return validationResults;
        }
    }
}
