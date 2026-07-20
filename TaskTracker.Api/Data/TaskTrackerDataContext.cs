using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Data
{
    public class TaskTrackerDataContext : DbContext
    {
        public TaskTrackerDataContext(DbContextOptions<TaskTrackerDataContext> options) : base(options)
        {

        }
        public DbSet<TaskItem> taskItems { get; set; }
    }
}