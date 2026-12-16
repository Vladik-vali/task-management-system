using System;
using System.Threading.Tasks;

namespace TaskManagement.Contracts;

public interface IAnalyticsService
{
    Task<ProjectAnalyticsDto> GetProjectAnalyticsAsync(Guid projectId);
}

public class ProjectAnalyticsDto
{
    public int TotalTasks { get; set; }
    public int ToDoTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int DoneTasks { get; set; }
    public int OverdueTasks { get; set; }
    public double CompletionPercentage { get; set; }
    public List<AssigneeStatsDto> AssigneeStats { get; set; } = new();
}

public class AssigneeStatsDto
{
    public Guid? AssigneeId { get; set; }
    public string AssigneeName { get; set; } = "Не назначен";
    public int TaskCount { get; set; }
}
