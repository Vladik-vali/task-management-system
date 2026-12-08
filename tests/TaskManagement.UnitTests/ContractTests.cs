using System;
using TaskManagement.Contracts;
using TaskManagement.Contracts.Entities;
using Xunit;

namespace TaskManagement.UnitTests;

public class ContractTests
{
    [Fact]
    public void AssignUserResult_Success_ShouldHaveNoError()
    {
        var result = new AssignUserResult(true, null);
        Assert.True(result.Success);
        Assert.Null(result.ErrorCode);
    }

    [Fact]
    public void AssignUserResult_Failure_ShouldHaveErrorCode()
    {
        var result = new AssignUserResult(false, "ERROR");
        Assert.False(result.Success);
        Assert.Equal("ERROR", result.ErrorCode);
    }

    [Fact]
    public void AssignTaskRequest_ShouldStoreIds()
    {
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var request = new AssignTaskRequest(taskId, userId);

        Assert.Equal(taskId, request.TaskId);
        Assert.Equal(userId, request.UserId);
    }

    [Fact]
    public void TaskItem_DefaultStatusIsToDo()
    {
        var task = new TaskItem();
        Assert.Equal("ToDo", task.Status);
    }

    [Fact]
    public void TaskItem_DefaultPriorityIsMedium()
    {
        var task = new TaskItem();
        Assert.Equal("Medium", task.Priority);
    }
}
