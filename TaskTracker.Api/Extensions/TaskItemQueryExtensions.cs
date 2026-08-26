using TaskTracker.Api.DTOs;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Extensions
{
    public static class TaskItemQueryExtensions
    {
        public static IQueryable<TaskItem> ApplyFilters(this IQueryable<TaskItem> query, GetTaskRequest request)
        {
            var priority = request.Priority?.Trim();
            var status = request.Status?.Trim();

            if (!string.IsNullOrWhiteSpace(priority))
                query = query.Where(task => task.Priority == priority);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(task => task.Status == status);

            return query;
        }

        public static IQueryable<TaskItem> ApplySorting(this IQueryable<TaskItem> query, GetTaskRequest request)
        {
            var sortBy = request.SortBy?.Trim().ToLowerInvariant();
            var sortDirection = request.SortDirection?.Trim().ToLowerInvariant();

            return (sortBy, sortDirection) switch
            {
                ("duedate", "desc") => query.OrderByDescending(task => task.DueDate).ThenBy(task => task.Id),
                ("duedate", _) => query.OrderBy(task => task.DueDate).ThenBy(task => task.Id),
                ("priority", "desc") => query.OrderByDescending(task => task.Priority).ThenBy(task => task.Id),
                ("priority", _) => query.OrderBy(task => task.Priority).ThenBy(task => task.Id),
                ("createdatutc", "desc") => query.OrderByDescending(task => task.CreatedAtUtc).ThenBy(task => task.Id),
                ("createdatutc", _) => query.OrderBy(task => task.CreatedAtUtc).ThenBy(task => task.Id),
                ("title", "desc") => query.OrderByDescending(task => task.Title).ThenBy(task => task.Id),
                ("title", _) => query.OrderBy(task => task.Title).ThenBy(task => task.Id),
                _ => query.OrderBy(task => task.Id)
            };
        }

        public static TaskItemResponse ToResponse(this TaskItem task)
        {
            return new TaskItemResponse(
                task.Id,
                task.Title,
                task.Description,
                task.DueDate,
                task.Priority,
                task.Status,
                task.CreatedAtUtc,
                task.CompletedAtUtc);
        }

        public static IReadOnlyList<TaskItemResponse> ToResponseList(this IEnumerable<TaskItem> tasks)
        {
            return tasks.Select(task => task.ToResponse()).ToList();
        }
    }
}
