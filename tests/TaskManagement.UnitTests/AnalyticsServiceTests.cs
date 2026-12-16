using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.Services;
using TaskManagement.Contracts.Entities;
using Xunit;

namespace TaskManagement.UnitTests;

public class AnalyticsServiceTests
{
    private AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetProjectAnalytics_EmptyProject_ReturnsZeroStats()
    {
        using var context = GetInMemoryDbContext();
        var service = new AnalyticsService(context);
        var result = await service.GetProjectAnalyticsAsync(Guid.NewGuid());

        Assert.Equal(0, result.TotalTasks);
        Assert.Equal(0, result.DoneTasks);
        Assert.Equal(0, result.CompletionPercentage);
    }

    [Fact]
    public async Task GetProjectAnalytics_WithTasks_CalculatesCorrectly()
    {
        using var context = GetInMemoryDbContext();
        var projectId = Guid.NewGuid();
        context.Tasks.AddRange(
            new TaskItem { Id = Guid.NewGuid(), ProjectId = projectId, Title = "Task1", Status = "ToDo", Priority = "Low" },
            new TaskItem { Id = Guid.NewGuid(), ProjectId = projectId, Title = "Task2", Status = "InProgress", Priority = "Medium" },
            new TaskItem { Id = Guid.NewGuid(), ProjectId = projectId, Title = "Task3", Status = "Done", Priority = "High" }
        );
        await context.SaveChangesAsync();

        var service = new AnalyticsService(context);
        var result = await service.GetProjectAnalyticsAsync(projectId);

        Assert.Equal(3, result.TotalTasks);
        Assert.Equal(1, result.ToDoTasks);
        Assert.Equal(1, result.InProgressTasks);
        Assert.Equal(1, result.DoneTasks);
        Assert.Equal(33.3, result.CompletionPercentage);
    }

    [Fact]
    public async Task GetProjectAnalytics_OverdueTasks_Counted()
    {
        using var context = GetInMemoryDbContext();
        var projectId = Guid.NewGuid();
        context.Tasks.AddRange(
            new TaskItem { Id = Guid.NewGuid(), ProjectId = projectId, Title = "Overdue", Status = "InProgress", Priority = "High", DueDate = DateTime.UtcNow.AddDays(-1) },
            new TaskItem { Id = Guid.NewGuid(), ProjectId = projectId, Title = "Done", Status = "Done", Priority = "Low", DueDate = DateTime.UtcNow.AddDays(-1) }
        );
        await context.SaveChangesAsync();

        var service = new AnalyticsService(context);
        var result = await service.GetProjectAnalyticsAsync(projectId);

        Assert.Equal(1, result.OverdueTasks); // только InProgress с просроченным сроком
    }
}
