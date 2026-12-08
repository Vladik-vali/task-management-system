using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TaskManagement.Contracts.Entities;
using Moq;
using TaskManagement.Contracts;
using TaskManagement.Tasks;
using Xunit;

namespace TaskManagement.UnitTests;

public class TaskServiceTests
{
    private readonly Mock<ILogger<TaskService>> _loggerMock;
    private readonly Mock<IUserService> _userServiceMock;
    private readonly TaskService _taskService;

    public TaskServiceTests()
    {
        _loggerMock = new Mock<ILogger<TaskService>>();
        _userServiceMock = new Mock<IUserService>();
        _taskService = new TaskService(_loggerMock.Object, _userServiceMock.Object);
    }

    [Fact] public async Task CreateTask_ValidData_ShouldReturnTrue() => Assert.True(await _taskService.CreateTaskAsync("Title", Guid.NewGuid(), CancellationToken.None));
    [Fact] public async Task CreateTask_EmptyTitle_ShouldReturnFalse() => Assert.False(await _taskService.CreateTaskAsync("", Guid.NewGuid(), CancellationToken.None));
    [Fact] public async Task CreateTask_WhitespaceTitle_ShouldReturnFalse() => Assert.False(await _taskService.CreateTaskAsync("   ", Guid.NewGuid(), CancellationToken.None));
    [Fact] public async Task CreateTask_NullTitle_ShouldReturnFalse() => Assert.False(await _taskService.CreateTaskAsync(null!, Guid.NewGuid(), CancellationToken.None));

    [Fact] public async Task CreateTask_EmptyProjectId_ShouldReturnFalse() => Assert.False(await _taskService.CreateTaskAsync("Title", Guid.Empty, CancellationToken.None));
    [Fact] public async Task CreateTask_ValidProjectId_ShouldReturnTrue() => Assert.True(await _taskService.CreateTaskAsync("Title", Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public async Task AssignUser_NullRequest_ShouldReturnError()
    {
        var result = await _taskService.AssignUserAsync(null!, CancellationToken.None);
        Assert.False(result.Success);
        Assert.Equal("INVALID_REQUEST", result.ErrorCode);
    }

    [Fact]
    public void TaskItem_ShouldInitializeWithDefaultValues()
    {
        var task = new TaskItem();
        Assert.NotNull(task);
        Assert.Equal("ToDo", task.Status);
        Assert.Equal("Medium", task.Priority);
    }

    [Fact]
    public void TaskItem_CanSetProperties()
    {
        var id = Guid.NewGuid();
        var task = new TaskItem { Id = id, Title = "Test" };
        Assert.Equal(id, task.Id);
        Assert.Equal("Test", task.Title);
    }
}
