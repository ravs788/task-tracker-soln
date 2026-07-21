using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaskTracker.Api.Data
{
    public class TaskTrackerDesignTimeDataContextFactory : IDesignTimeDbContextFactory<TaskTrackerDataContext>
    {
        public TaskTrackerDataContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<TaskTrackerDataContext>();

            optionsBuilder.UseSqlite("Data Source=Data/tasktracker.db");

            return new TaskTrackerDataContext(optionsBuilder.Options);
        }
    }
}
