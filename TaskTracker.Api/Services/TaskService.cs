using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Data;
using TaskTracker.Api.DTOs;
using TaskTracker.Api.Enums;
using TaskTracker.Api.Extensions;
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
            return await _dataContext.taskItems
                .ApplyFilters(request)
                .ApplySorting(request)
                .ToListAsync();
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
                Priority = Enum.Parse<TaskPriority>(request.Priority!),
                Status = TaskItemStatus.Todo,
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
            task.Priority = Enum.Parse<TaskPriority>(request.Priority!);

            await _dataContext.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem?> MarkCompletedAsync(int id)
        {
            var task = await GetByIdAsync(id);
            if (task is null)
                return null;

            task.Status = TaskItemStatus.Completed;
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
