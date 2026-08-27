using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Enums;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Data
{
    public class TaskTrackerDataContext : DbContext
    {
        public TaskTrackerDataContext(DbContextOptions<TaskTrackerDataContext> options) : base(options)
        {

        }
        public DbSet<TaskItem> taskItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskItem>()
                .Property(task => task.Priority)
                .HasConversion<string>();

            modelBuilder.Entity<TaskItem>()
                .Property(task => task.Status)
                .HasConversion(
                    status => status == TaskItemStatus.InProgress ? "In Progress" : status.ToString(),
                    value => value == "In Progress" ? TaskItemStatus.InProgress : Enum.Parse<TaskItemStatus>(value));
        }
    }
}
