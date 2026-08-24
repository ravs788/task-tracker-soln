using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskTracker.Api.DTOs;

namespace TaskTracker.Api.Tests.Integration.Tests
{
    public class TaskApiIntegrationTests : IClassFixture<TaskApiTestFactory>
    {
        private readonly HttpClient _client;

        public TaskApiIntegrationTests(TaskApiTestFactory factory)
        {
            _client = factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });
        }

        [Fact]
        public async Task GetAll_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/tasks");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetAll_FiltersByPriority()
        {
            var response = await _client.GetAsync("/api/tasks?priority=High");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var tasks = await response.Content.ReadFromJsonAsync<List<TaskItemResponse>>();

            Assert.NotNull(tasks);
            Assert.NotEmpty(tasks);
            Assert.All(tasks, task => Assert.Equal("High", task.Priority));
        }

        [Fact]
        public async Task GetAll_SortsByDueDateDescending()
        {
            var response = await _client.GetAsync("/api/tasks?sortBy=dueDate&sortDirection=desc");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var tasks = await response.Content.ReadFromJsonAsync<List<TaskItemResponse>>();

            Assert.NotNull(tasks);
            Assert.True(tasks.Count >= 2);
            AssertDueDatesAreSortedDescending(tasks);
        }

        [Theory]
        [InlineData(
            "/api/tasks?status=Blocked",
            nameof(GetTaskRequest.Status),
            "Status must be either of Todo, In Progress or Completed")]
        [InlineData(
            "/api/tasks?priority=Urgent",
            nameof(GetTaskRequest.Priority),
            "Priority must be either of Low, Medium or High")]
        [InlineData(
            "/api/tasks?sortBy=description",
            nameof(GetTaskRequest.SortBy),
            "SortBy must be from id, title, dueDate, priority, createdAtUtc only")]
        [InlineData(
            "/api/tasks?sortDirection=sideways",
            nameof(GetTaskRequest.SortDirection),
            "SortDirection must be from asc, desc only")]

        public async Task GetAll_ReturnsBadRequest_WhenQueryParameterIsInvalid(
            string url,
            string expectedField,
            string expectedMessage)
        {
            var response = await _client.GetAsync(url);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal((int)HttpStatusCode.BadRequest, problem.Status);
            Assert.True(problem.Errors.ContainsKey(expectedField));
            Assert.Contains(expectedMessage, problem.Errors[expectedField]);
        }

        [Fact]
        public async Task GetByID_ReturnsOk_WhenCorrectId()
        {
            var response = await _client.GetAsync("/api/tasks/1");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetByID_ReturnsNotFound_WhenMissing()
        {
            var response = await _client.GetAsync("/api/tasks/9999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateTask_ReturnsCreated()
        {
            var createdTask = await CreateTaskAsync(
                "Learn integration testing",
                "Send real HTTP request",
                "High");

            Assert.True(createdTask.Id > 0);
            Assert.Equal("Learn integration testing", createdTask.Title);
            Assert.Equal("Send real HTTP request", createdTask.Description);
            Assert.Equal("High", createdTask.Priority);
            Assert.Equal("Todo", createdTask.Status);
            Assert.NotEqual(default, createdTask.CreatedAtUtc);
            Assert.Null(createdTask.CompletedAtUtc);
        }

        [Fact]
        public async Task CreateTask_ReturnsBadRequest_WhenTitleIsMissing()
        {
            var request = new
            {
                description = "Send invalid HTTP request",
                dueDate = "2026-07-20T00:00:00",
                priority = "High"
            };

            var response = await _client.PostAsJsonAsync("/api/tasks", request);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal((int)HttpStatusCode.BadRequest, problem.Status);
            Assert.True(problem.Errors.ContainsKey("Title"));
            Assert.Contains("Title is required", problem.Errors["Title"]);

        }

        [Fact]
        public async Task CreateTask_ReturnsBadRequest_WhenPriorityIsMissing()
        {
            var request = new
            {
                description = "Send invalid HTTP request",
                dueDate = "2026-07-20T00:00:00",
                title = "Title is missing"
            };

            var response = await _client.PostAsJsonAsync("/api/tasks", request);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal((int)HttpStatusCode.BadRequest, problem.Status);
            Assert.True(problem.Errors.ContainsKey("Priority"));
            Assert.Contains("Priority is required", problem.Errors["Priority"]);
        }

        [Fact]
        public async Task CreateTask_ReturnsBadRequest_WhenPriorityIsIncorrect()
        {
            var request = new
            {
                description = "Send invalid HTTP request",
                dueDate = "2026-07-20T00:00:00",
                title = "Title is missing",
                priority = "Urgent"
            };

            var response = await _client.PostAsJsonAsync("/api/tasks", request);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal((int)HttpStatusCode.BadRequest, problem.Status);
            Assert.True(problem.Errors.ContainsKey("Priority"));
            Assert.Contains("Priority must be either of Low, Medium or High", problem.Errors["Priority"]);
        }

        [Fact]
        public async Task PatchTask_ReturnsOk()
        {
            var createdTask = await CreateTaskAsync(
                "Task to patch",
                "Created before patch",
                "High");

            var response = await _client.PatchAsync($"/api/tasks/{createdTask.Id}", new StringContent("", Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var patchedTask = await response.Content.ReadFromJsonAsync<TaskItemResponse>();

            Assert.NotNull(patchedTask);
            Assert.Equal(createdTask.Id, patchedTask.Id);
            Assert.Equal("Completed", patchedTask.Status);
            Assert.NotNull(patchedTask.CompletedAtUtc);
        }

        [Fact]
        public async Task PatchTask_ReturnsNotFound_IDNotExist()
        {
            var response = await _client.PatchAsync("/api/tasks/999", new StringContent("", Encoding.UTF8, "application/json"));
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task UpdateTask_ReturnsOk()
        {
            var createdTask = await CreateTaskAsync(
                "Task to update",
                "Created before update",
                "High");

            var updateRequest = new
            {
                title = "Updated Learn integration testing",
                description = "Send updated real HTTP request",
                dueDate = "2026-07-20T00:00:00",
                priority = "High"
            };

            var response = await _client.PutAsJsonAsync($"/api/tasks/{createdTask.Id}", updateRequest);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var updatedTask = await response.Content.ReadFromJsonAsync<TaskItemResponse>();

            Assert.NotNull(updatedTask);
            Assert.Equal(createdTask.Id, updatedTask.Id);
            Assert.Equal("Updated Learn integration testing", updatedTask.Title);
            Assert.Equal("Send updated real HTTP request", updatedTask.Description);
            Assert.Equal("High", updatedTask.Priority);

            var getResponse = await _client.GetAsync($"/api/tasks/{createdTask.Id}");
            var fetchedTask = await getResponse.Content.ReadFromJsonAsync<TaskItemResponse>();

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            Assert.NotNull(fetchedTask);
            Assert.Equal("Updated Learn integration testing", fetchedTask.Title);
        }

        [Fact]
        public async Task UpdateTask_ReturnsNotFound_IDNotExist()
        {
            var request = new
            {
                title = "Updated Learn integration testing",
                description = "Send updated real HTTP request",
                dueDate = "2026-07-20T00:00:00",
                priority = "High"
            };
            var response = await _client.PutAsJsonAsync("/api/tasks/999", request);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteTask_ReturnsOk()
        {
            var createdTask = await CreateTaskAsync(
                "Task to delete",
                "Created before delete",
                "High");

            var response = await _client.DeleteAsync($"/api/tasks/{createdTask.Id}");

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            var getResponse = await _client.GetAsync($"/api/tasks/{createdTask.Id}");

            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task DeleteTask_ReturnsNotFound_IDNotExists()
        {
            var response = await _client.DeleteAsync("/api/tasks/200");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private async Task<TaskItemResponse> CreateTaskAsync(string title, string description, string priority)
        {
            var request = new
            {
                title,
                description,
                dueDate = "2026-07-20T00:00:00",
                priority
            };

            var response = await _client.PostAsJsonAsync("/api/tasks", request);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var createdTask = await response.Content.ReadFromJsonAsync<TaskItemResponse>();

            Assert.NotNull(createdTask);

            return createdTask;
        }

        private static void AssertDueDatesAreSortedDescending(IReadOnlyList<TaskItemResponse> tasks)
        {
            for (var i = 0; i < tasks.Count - 1; i++)
            {
                Assert.True(
                    tasks[i].DueDate >= tasks[i + 1].DueDate,
                    $"Expected task at index {i} with due date {tasks[i].DueDate:O} to be >= task at index {i + 1} with due date {tasks[i + 1].DueDate:O}.");
            }
        }

    }
}
