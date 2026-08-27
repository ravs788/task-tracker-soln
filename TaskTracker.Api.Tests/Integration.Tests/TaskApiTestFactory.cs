using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TaskTracker.Api.Data;
using TaskTracker.Api.Enums;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Tests.Integration.Tests
{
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

                dataContext.Database.Migrate();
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
                    DueDate = new DateTime(2026, 7, 25),
                    Priority = TaskPriority.High,
                    Status = TaskItemStatus.InProgress,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new TaskItem
                {
                    Id = 2,
                    Title = "Create a new Post API",
                    Description = "Creating a new Post API for creating a new Task Item",
                    DueDate = new DateTime(2026, 7, 20),
                    Priority = TaskPriority.Medium,
                    Status = TaskItemStatus.InProgress,
                    CreatedAtUtc = DateTime.UtcNow
                });

            dataContext.SaveChanges();
        }
    }
}
