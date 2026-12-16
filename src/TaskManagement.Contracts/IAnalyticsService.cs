using System;
using System.Threading.Tasks;

namespace TaskManagement.Contracts;

public interface IAnalyticsService
{
    Task<AnalyticsSummaryDto> GetProjectSummaryAsync(Guid projectId);
}

public class AnalyticsSummaryDto
{
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int ToDoTasks { get; set; }
}
