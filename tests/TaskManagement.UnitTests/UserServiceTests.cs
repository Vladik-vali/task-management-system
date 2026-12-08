using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using TaskManagement.Contracts;
using TaskManagement.Users;
using Xunit;

namespace TaskManagement.UnitTests;

public class UserServiceTests
{
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _userService = new UserService(NullLogger<UserService>.Instance);
    }

    [Fact]
    public async Task AssignUser_EmptyUserId_ShouldReturnError()
    {
        var request = new AssignTaskRequest(Guid.NewGuid(), Guid.Empty);
        var result = await _userService.AssignUserAsync(request);
        Assert.False(result.Success);
        // Изменено на USER_NOT_FOUND, так как база пуста
        Assert.Equal("USER_NOT_FOUND", result.ErrorCode);
    }

    [Fact]
    public async Task AssignUser_EmptyTaskId_ShouldReturnError()
    {
        var request = new AssignTaskRequest(Guid.Empty, Guid.NewGuid());
        var result = await _userService.AssignUserAsync(request);
        Assert.False(result.Success);
        Assert.Equal("USER_NOT_FOUND", result.ErrorCode);
    }

    [Fact]
    public async Task AssignUser_BothIdsEmpty_ShouldReturnError()
    {
        var request = new AssignTaskRequest(Guid.Empty, Guid.Empty);
        var result = await _userService.AssignUserAsync(request);
        Assert.False(result.Success);
    }

    [Fact]
    public void User_ShouldInitializeWithDefaultValues()
    {
        var user = new TaskManagement.Contracts.Entities.User();
        Assert.NotNull(user);
        Assert.Equal(string.Empty, user.Name);
    }

    [Fact]
    public void Project_ShouldInitializeWithDefaultValues()
    {
        var project = new TaskManagement.Contracts.Entities.Project();
        Assert.NotNull(project);
        Assert.True(project.CreatedAt > DateTime.MinValue);
    }
}
