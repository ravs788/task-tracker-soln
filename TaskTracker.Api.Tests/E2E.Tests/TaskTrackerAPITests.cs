using System.Net;
using Microsoft.Playwright;
using TaskTracker.Api.Tests.Helpers;
using TaskTracker.Api.DTOs;

namespace TaskTracker.Api.Tests.E2E.Tests
{
    public class TaskTrackerAPITests : IAsyncLifetime
    {
        private IPlaywright _playwright = null!;
        private IAPIRequestContext _request = null!;
        private APITestConfig _testConfig = null!;
        private readonly List<int> _createdTaskIds = new();

        public async Task InitializeAsync()
        {

            _testConfig = APITestConfig.Load("testsettings.properties");
            _playwright = await Playwright.CreateAsync();
            _request = await _playwright.APIRequest.NewContextAsync(new()
            {
                BaseURL = _testConfig.BaseURL,
                Timeout = _testConfig.TimeOutMS
            });
        }

        public async Task DisposeAsync()
        {
            await DeleteCreatedTasksAsync();

            await _request.DisposeAsync();
            _playwright.Dispose();
        }

        [Fact]
        public async Task GetTasks_ReturnsOk()
        {
            var response = await _request.GetAsync("/api/tasks");
            var responseJson = await response.TextAsync();
            Console.WriteLine(responseJson);

            Assert.Equal((int)HttpStatusCode.OK, response.Status);
        }

        [Fact]
        public async Task GetTasks_SortsByDueDateDescending()
        {
            var titlePrefix = $"Sort test task {Guid.NewGuid()}";

            await CreateTaskAsync($"{titlePrefix} older", new DateTime(2026, 11, 20));
            await CreateTaskAsync($"{titlePrefix} newer", new DateTime(2026, 12, 20));

            var response = await _request.GetAsync("/api/tasks?sortBy=dueDate&sortDirection=desc");

            Assert.Equal((int)HttpStatusCode.OK, response.Status);

            var tasks = await response.JsonAsync<List<TaskItemResponse>>();

            Assert.NotNull(tasks);

            var testTasks = tasks
                .Where(task => task.Title.StartsWith(titlePrefix, StringComparison.Ordinal))
                .ToList();

            Assert.Equal(2, testTasks.Count);
            AssertDueDatesAreSortedDescending(testTasks);
        }

        [Fact]
        public async Task GetTaskByID_ReturnsOk()
        {
            var createdTask = await CreateTaskAsync("Get by id test task");

            var response = await _request.GetAsync($"/api/tasks/{createdTask.Id}");

            Assert.Equal((int)HttpStatusCode.OK, response.Status);

            var task = await response.JsonAsync<TaskItemResponse>();

            Assert.NotNull(task);
            Assert.Equal(createdTask.Id, task.Id);
            Assert.Equal(createdTask.Title, task.Title);
        }

        [Fact]
        public async Task GetTaskByID_ReturnNotFound_IncorrectId()
        {
            var response = await _request.GetAsync("/api/tasks/9999");
            Assert.Equal((int)HttpStatusCode.NotFound, response.Status);
        }

        [Fact]
        public async Task CreateTask_ReturnsCreated()
        {
            var createdTask = await CreateTaskAsync("Newly Created Task");

            Assert.True(createdTask.Id > 0);
            Assert.StartsWith("Newly Created Task", createdTask.Title, StringComparison.Ordinal);
            Assert.Equal("Created by Playwright API test", createdTask.Description);
            Assert.Equal("Medium", createdTask.Priority);
            Assert.Equal("Todo", createdTask.Status);
        }

        [Fact]
        public async Task CreateTask_ReturnsBadRequest_WhenTitleMissing()
        {

            var response = await _request.PostAsync("/api/tasks", new()
            {
                DataObject = new
                {
                    Description = "Newly Created Errored Task",
                    DueDate = new DateTime(2026, 11, 20),
                    Priority = "Medium"
                }
            });

            Assert.Equal((int)HttpStatusCode.BadRequest, response.Status);

        }

        [Fact]
        public async Task CreateTask_ReturnsBadRequest_WhenPriorityInvalid()
        {
            var response = await _request.PostAsync("/api/tasks", new()
            {
                DataObject = new
                {
                    Title = "New API Call",
                    Description = "Newly Created Errored Task",
                    DueDate = new DateTime(2026, 11, 20),
                    Priority = "Mediums"
                }
            });

            Assert.Equal((int)HttpStatusCode.BadRequest, response.Status);
        }

        [Fact]
        public async Task DeleteTask_ReturnsNoContent_Success()
        {
            var createdTask = await CreateTaskAsync("Delete test task");

            var deleteResponse = await _request.DeleteAsync($"/api/tasks/{createdTask.Id}");

            Assert.Equal((int)HttpStatusCode.NoContent, deleteResponse.Status);

            var getDeletedReponse = await _request.GetAsync($"/api/tasks/{createdTask.Id}");

            Assert.Equal((int)HttpStatusCode.NotFound, getDeletedReponse.Status);

        }

        [Fact]
        public async Task UpdateTask_ReturnsOk_Success()
        {
            var createdTask = await CreateTaskAsync("Update test task");

            var updateResponse = await _request.PutAsync($"/api/tasks/{createdTask.Id}", new()
            {
                DataObject = new
                {
                    Title = "Updated Playwright Task",
                    Description = "Updated from Playwright API test",
                    DueDate = new DateTime(2026, 12, 20),
                    Priority = "High"
                }
            });

            Assert.Equal((int)HttpStatusCode.OK, updateResponse.Status);

            var updatedTask = await updateResponse.JsonAsync<TaskItemResponse>();

            Assert.NotNull(updatedTask);
            Assert.Equal(createdTask.Id, updatedTask.Id);
            Assert.Equal("Updated Playwright Task", updatedTask.Title);
            Assert.Equal("Updated from Playwright API test", updatedTask.Description);
            Assert.Equal("High", updatedTask.Priority);
        }

        [Fact]
        public async Task UpdateTask_ReturnsNotFound_WhenIdDoesNotExist()
        {
            var updateResponse = await _request.PutAsync("/api/tasks/999999", new()
            {
                DataObject = new
                {
                    Title = "Updated missing task",
                    Description = "This task should not exist",
                    DueDate = new DateTime(2026, 12, 20),
                    Priority = "Medium"
                }
            });

            Assert.Equal((int)HttpStatusCode.NotFound, updateResponse.Status);
        }

        [Fact]
        public async Task PatchTask_ReturnsOk_Success()
        {
            var createdTask = await CreateTaskAsync("Patch test task");

            var patchResponse = await _request.PatchAsync(
                $"/api/tasks/{createdTask.Id}",
                new() { Data = string.Empty });

            Assert.Equal((int)HttpStatusCode.OK, patchResponse.Status);

            var patchedTask = await patchResponse.JsonAsync<TaskItemResponse>();

            Assert.NotNull(patchedTask);
            Assert.Equal(createdTask.Id, patchedTask.Id);
            Assert.Equal("Completed", patchedTask.Status);
            Assert.NotNull(patchedTask.CompletedAtUtc);
        }

        [Fact]
        public async Task PatchTask_ReturnsNotFound_WhenIdDoesNotExist()
        {
            var patchResponse = await _request.PatchAsync(
                "/api/tasks/999999",
                new() { Data = string.Empty });

            Assert.Equal((int)HttpStatusCode.NotFound, patchResponse.Status);
        }

        private async Task<TaskItemResponse> CreateTaskAsync(string titlePrefix)
        {
            return await CreateTaskAsync(titlePrefix, new DateTime(2026, 11, 20));
        }

        private async Task<TaskItemResponse> CreateTaskAsync(string titlePrefix, DateTime dueDate)
        {
            var response = await _request.PostAsync("/api/tasks", new()
            {
                DataObject = new
                {
                    Title = $"{titlePrefix} {Guid.NewGuid()}",
                    Description = "Created by Playwright API test",
                    DueDate = dueDate,
                    Priority = "Medium"
                }
            });

            Assert.Equal((int)HttpStatusCode.Created, response.Status);

            var createdTask = await response.JsonAsync<TaskItemResponse>();

            Assert.NotNull(createdTask);
            _createdTaskIds.Add(createdTask.Id);

            return createdTask;
        }

        private async Task DeleteCreatedTasksAsync()
        {
            foreach (var taskId in _createdTaskIds.Distinct())
            {
                try
                {
                    var response = await _request.DeleteAsync($"/api/tasks/{taskId}");

                    if (response.Status != (int)HttpStatusCode.NoContent
                        && response.Status != (int)HttpStatusCode.NotFound)
                    {
                        Console.WriteLine($"Cleanup could not delete task {taskId}. Status: {response.Status}");
                    }
                }
                catch (Exception exception)
                {
                    Console.WriteLine($"Cleanup could not delete task {taskId}. Error: {exception.Message}");
                }
            }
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
