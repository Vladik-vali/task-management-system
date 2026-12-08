using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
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

    [Fact]
    public async Task CreateTask_ValidData_ShouldReturnTrue()
    {
        // Act
        var result = await _taskService.CreateTaskAsync("Valid Title", Guid.NewGuid(), CancellationToken.None);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task CreateTask_EmptyTitle_ShouldReturnFalse()
    {
        // Act
        var result = await _taskService.CreateTaskAsync("", Guid.NewGuid(), CancellationToken.None);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CreateTask_EmptyProjectId_ShouldReturnFalse()
    {
        // Act
        var result = await _taskService.CreateTaskAsync("Valid Title", Guid.Empty, CancellationToken.None);

        // Assert
        Assert.False(result); // Этот тест мы добавляли на этапе 4
    }

    [Fact]
    public async Task AssignUser_NullRequest_ShouldReturnError()
    {
        // Act
        var result = await _taskService.AssignUserAsync(null!, CancellationToken.None);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("INVALID_REQUEST", result.ErrorCode);
    }
}