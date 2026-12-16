using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Contracts;

namespace TaskManagement.Api.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly AppDbContext _context;

    public AnalyticsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProjectAnalyticsDto> GetProjectAnalyticsAsync(Guid projectId)
    {
        var tasks = await _context.Tasks
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();

        var users = await _context.Users.ToListAsync();
        var now = DateTime.UtcNow;

        var dto = new ProjectAnalyticsDto
        {
            TotalTasks = tasks.Count,
            ToDoTasks = tasks.Count(t => t.Status == "ToDo"),
            InProgressTasks = tasks.Count(t => t.Status == "InProgress"),
            DoneTasks = tasks.Count(t => t.Status == "Done"),
            OverdueTasks = tasks.Count(t => t.DueDate.HasValue && t.DueDate.Value < now && t.Status != "Done"),
            CompletionPercentage = tasks.Count > 0
                ? Math.Round((double)tasks.Count(t => t.Status == "Done") / tasks.Count * 100, 1)
                : 0
        };

        dto.AssigneeStats = tasks
            .GroupBy(t => t.AssigneeId)
            .Select(g => new AssigneeStatsDto
            {
                AssigneeId = g.Key,
                AssigneeName = g.Key.HasValue
                    ? users.FirstOrDefault(u => u.Id == g.Key.Value)?.Name ?? "Не назначен"
                    : "Не назначен",
                TaskCount = g.Count()
            })
            .ToList();

        return dto;
    }
}
