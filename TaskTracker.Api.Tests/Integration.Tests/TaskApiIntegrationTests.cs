using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TaskTracker.Api.Data;
using TaskTracker.Api.Models;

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
            var request = new
            {
                title = "Learn integration testing",
                description = "Send real HTTP request",
                dueDate = "2026-07-20T00:00:00",
                priority = "High"
            };

            var response = await _client.PostAsJsonAsync("/api/tasks", request);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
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
        }

        [Fact]
        public async Task PatchTask_ReturnsOk()
        {
            var response = await _client.PatchAsync("/api/tasks/1", new StringContent("", Encoding.UTF8, "application/json"));
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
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
            var request = new
            {
                title = "Updated Learn integration testing",
                description = "Send updated real HTTP request",
                dueDate = "2026-07-20T00:00:00",
                priority = "High"
            };
            var response = await _client.PutAsJsonAsync("/api/tasks/1", request);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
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
            var response = await _client.DeleteAsync("/api/tasks/2");
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task DeleteTask_ReturnsNotFound_IDNotExists()
        {
            var response = await _client.DeleteAsync("/api/tasks/200");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

    }

    public class TaskApiTestFactory : WebApplicationFactory<Program>, IDisposable
    {
        private SqliteConnection _connection = null!;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<TaskTrackerDataContext>>();

                _connection = new SqliteConnection("Data Source=:memory:");
                _connection.Open();

                services.AddDbContext<TaskTrackerDataContext>(options =>
                    options.UseSqlite(_connection));

                using var serviceProvider = services.BuildServiceProvider();
                using var scope = serviceProvider.CreateScope();
                var dataContext = scope.ServiceProvider.GetRequiredService<TaskTrackerDataContext>();

                dataContext.Database.EnsureCreated();
                SeedTasks(dataContext);
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                _connection.Dispose();
            }
        }

        private static void SeedTasks(TaskTrackerDataContext dataContext)
        {
            dataContext.taskItems.AddRange(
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

            dataContext.SaveChanges();
        }
    }
}
