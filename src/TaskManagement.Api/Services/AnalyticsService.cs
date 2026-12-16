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

    public async Task<AnalyticsSummaryDto> GetProjectSummaryAsync(Guid projectId)
    {
        var tasks = await _context.Tasks
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();

        return new AnalyticsSummaryDto
        {
            TotalTasks = tasks.Count,
            CompletedTasks = tasks.Count(t => t.Status == "Done"),
            InProgressTasks = tasks.Count(t => t.Status == "InProgress"),
            ToDoTasks = tasks.Count(t => t.Status == "ToDo")
        };
    }
}
