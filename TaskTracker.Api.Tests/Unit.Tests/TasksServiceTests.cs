using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Data;
using TaskTracker.Api.DTOs;
using TaskTracker.Api.Models;
using TaskTracker.Api.Services;

namespace TaskTracker.Api.Tests.Unit.Tests
{
    public class TasksServiceTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly TaskTrackerDataContext _dataContext;
        private readonly TaskService _taskService;

        public TasksServiceTests()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<TaskTrackerDataContext>()
                .UseSqlite(_connection)
                .Options;

            _dataContext = new TaskTrackerDataContext(options);
            _dataContext.Database.EnsureCreated();
            SeedTasks();

            _taskService = new TaskService(_dataContext);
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
                    DueDate = DateTime.Now,
                    Priority = "High",
                    Status = "In Progress",
                    CreatedAtUtc = DateTime.Now
                },
                new TaskItem
                {
                    Id = 2,
                    Title = "Create a new Post API",
                    Description = "Creating a new Post API for creating a new Task Item",
                    DueDate = DateTime.Now,
                    Priority = "Medium",
                    Status = "In Progress",
                    CreatedAtUtc = DateTime.Now
                });

            _dataContext.SaveChanges();
        }

        [Fact]
        public async Task GetAll_ReturnsDefaultTasks()
        {
            var tasks = await _taskService.GetAllAsync();

            Assert.NotEmpty(tasks);
            Assert.Equal(2, tasks.Count);
        }

        [Fact]
        public async Task GetByID_ReturnsTask_WhenItExists()
        {
            var task = await _taskService.GetByIdAsync(1);

            Assert.NotNull(task);
            Assert.Equal(1, task.Id);
        }

        [Fact]
        public async Task GetByID_ReturnsNull_WhenNotFound()
        {
            var task = await _taskService.GetByIdAsync(999);

            Assert.Null(task);
        }

        [Fact]
        public async Task CreateTaskItem_Successful()
        {
            var request = new CreateTaskRequest
            {
                Title = "Write service tests",
                Description = "Test TaskService directly",
                DueDate = new DateTime(2026, 7, 25),
                Priority = "High"
            };

            var task = await _taskService.CreateTaskItemAsync(request);

            Assert.Equal(3, task.Id);
            Assert.Equal("Write service tests", task.Title);
            Assert.Equal("Todo", task.Status);
            Assert.NotEqual(default, task.CreatedAtUtc);
            Assert.Null(task.CompletedAtUtc);
        }

        [Fact]
        public async Task Update_ReturnsUpdatedTask_WhenTaskExists()
        {
            var request = new UpdateTaskRequest
            {
                Title = "Updated title",
                Description = "Updated description",
                DueDate = new DateTime(2026, 7, 26),
                Priority = "Medium"
            };

            var task = await _taskService.UpdateAsync(1, request);

            Assert.NotNull(task);
            Assert.Equal("Updated title", task.Title);
            Assert.Equal("Updated description", task.Description);
            Assert.Equal(new DateTime(2026, 7, 26), task.DueDate);
            Assert.Equal("Medium", task.Priority);
        }

        [Fact]
        public async Task Update_ReturnsNull_WhenTaskDoesNotExist()
        {
            var request = new UpdateTaskRequest
            {
                Title = "Updated title",
                Priority = "Low"
            };

            var task = await _taskService.UpdateAsync(999, request);

            Assert.Null(task);
        }

        [Fact]
        public async Task MarkCompleted_SetsCompletedStatus_WhenTaskExists()
        {
            var task = await _taskService.MarkCompletedAsync(1);

            Assert.NotNull(task);
            Assert.Equal("Completed", task.Status);
            Assert.NotNull(task.CompletedAtUtc);
        }

        [Fact]
        public async Task MarkCompleted_ReturnsNull_WhenTaskDoesNotExist()
        {
            var task = await _taskService.MarkCompletedAsync(999);

            Assert.Null(task);
        }

        [Fact]
        public async Task Delete_ReturnsTrueAndRemovesTask_WhenTaskExists()
        {
            var deleted = await _taskService.DeleteAsync(1);
            var task = await _taskService.GetByIdAsync(1);

            Assert.True(deleted);
            Assert.Null(task);
        }

        [Fact]
        public async Task Delete_ReturnsFalse_WhenTaskDoesNotExist()
        {
            var deleted = await _taskService.DeleteAsync(999);

            Assert.False(deleted);
        }
    }
}
