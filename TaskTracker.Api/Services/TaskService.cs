using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Data;
using TaskTracker.Api.DTOs;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Services
{
    public class TaskService
    {
        private readonly TaskTrackerDataContext _dataContext;

        public TaskService(TaskTrackerDataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task<List<TaskItem>> GetAllAsync(GetTaskRequest request)
        {
            var query = _dataContext.taskItems.AsQueryable();

            query = ApplyFilters(query, request);
            query = ApplySorting(query, request);

            return await query.ToListAsync();
        }

        private static IQueryable<TaskItem> ApplyFilters(IQueryable<TaskItem> query, GetTaskRequest request)
        {
            var priority = request.Priority?.Trim();
            var status = request.Status?.Trim();

            if (!string.IsNullOrWhiteSpace(priority))
                query = query.Where(task => task.Priority == priority);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(task => task.Status == status);

            return query;
        }

        private static IQueryable<TaskItem> ApplySorting(IQueryable<TaskItem> query, GetTaskRequest request)
        {
            var sortBy = request.SortBy?.Trim().ToLowerInvariant();
            var sortDescending = string.Equals(request.SortDirection?.Trim(), "desc", StringComparison.OrdinalIgnoreCase);

            return sortBy switch
            {
                "duedate" => sortDescending
                    ? query.OrderByDescending(task => task.DueDate).ThenBy(task => task.Id)
                    : query.OrderBy(task => task.DueDate).ThenBy(task => task.Id),
                "priority" => sortDescending
                    ? query.OrderByDescending(task => task.Priority).ThenBy(task => task.Id)
                    : query.OrderBy(task => task.Priority).ThenBy(task => task.Id),
                "createdatutc" => sortDescending
                    ? query.OrderByDescending(task => task.CreatedAtUtc).ThenBy(task => task.Id)
                    : query.OrderBy(task => task.CreatedAtUtc).ThenBy(task => task.Id),
                "title" => sortDescending
                    ? query.OrderByDescending(task => task.Title).ThenBy(task => task.Id)
                    : query.OrderBy(task => task.Title).ThenBy(task => task.Id),
                _ => query.OrderBy(task => task.Id)
            };
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _dataContext.taskItems.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<TaskItem> CreateTaskItemAsync(CreateTaskRequest request)
        {
            var task = new TaskItem()
            {
                Title = request.Title ?? string.Empty,
                Description = request.Description,
                DueDate = request.DueDate,
                Priority = request.Priority ?? string.Empty,
                Status = "Todo",
                CreatedAtUtc = DateTime.UtcNow,
                CompletedAtUtc = null
            };
            await _dataContext.taskItems.AddAsync(task);
            await _dataContext.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem?> UpdateAsync(int id, UpdateTaskRequest request)
        {
            var task = await GetByIdAsync(id);
            if (task is null)
                return null;

            task.Title = request.Title ?? string.Empty;
            task.Description = request.Description;
            task.DueDate = request.DueDate;
            task.Priority = request.Priority ?? string.Empty;

            await _dataContext.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem?> MarkCompletedAsync(int id)
        {
            var task = await GetByIdAsync(id);
            if (task is null)
                return null;

            task.Status = "Completed";
            task.CompletedAtUtc = DateTime.UtcNow;

            await _dataContext.SaveChangesAsync();
            return task;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await GetByIdAsync(id);
            if (task is null)
                return false;

            _dataContext.taskItems.Remove(task);
            await _dataContext.SaveChangesAsync();
            return true;
        }

    }
}
