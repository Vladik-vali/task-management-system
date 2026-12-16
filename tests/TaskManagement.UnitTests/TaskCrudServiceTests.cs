using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.Services;
using TaskManagement.Contracts.Entities;
using Xunit;

namespace TaskManagement.UnitTests;

public class TaskCrudServiceTests
{
    private AppDbContext GetContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateTask_ValidProject_ShouldCreate()
    {
        using var context = GetContext();
        var project = new Project { Title = "P1", Description = "D" };
        context.Projects.Add(project);
        await context.SaveChangesAsync();

        var service = new TaskCrudService(context);
        var task = new TaskItem { Title = "T1", ProjectId = project.Id, Status = "ToDo", Priority = "Low" };

        var result = await service.CreateTaskAsync(task);

        Assert.NotNull(result);
        Assert.Equal("T1", result.Title);
    }

    [Fact]
    public async Task CreateTask_NonExistentProject_ShouldThrow()
    {
        using var context = GetContext();
        var service = new TaskCrudService(context);
        var task = new TaskItem { Title = "T1", ProjectId = Guid.NewGuid(), Status = "ToDo", Priority = "Low" };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateTaskAsync(task));
    }

    [Fact]
    public async Task CreateTask_NonExistentAssignee_ShouldThrow()
    {
        using var context = GetContext();
        var project = new Project { Title = "P1", Description = "D" };
        context.Projects.Add(project);
        await context.SaveChangesAsync();

        var service = new TaskCrudService(context);
        var task = new TaskItem { Title = "T1", ProjectId = project.Id, AssigneeId = Guid.NewGuid(), Status = "ToDo", Priority = "Low" };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateTaskAsync(task));
    }

    [Fact]
    public async Task UpdateTask_ValidTransition_ShouldReturnTrue()
    {
        using var context = GetContext();
        var project = new Project { Title = "P1", Description = "D" };
        context.Projects.Add(project);
        await context.SaveChangesAsync();

        var service = new TaskCrudService(context);
        var task = await service.CreateTaskAsync(new TaskItem { Title = "T1", ProjectId = project.Id, Status = "ToDo", Priority = "Low" });

        task.Status = "InProgress";
        var result = await service.UpdateTaskAsync(task.Id, task);
        Assert.True(result);
    }

    [Fact]
    public async Task AssignUser_Existing_ShouldReturnTrue()
    {
        using var context = GetContext();
        var user = new User { Name = "u1", Email = "u1@mail.com", Password = "hash", Role = "User" };
        var project = new Project { Title = "P1", Description = "D" };
        context.Users.Add(user);
        context.Projects.Add(project);
        await context.SaveChangesAsync();

        var service = new TaskCrudService(context);
        var task = await service.CreateTaskAsync(new TaskItem { Title = "T1", ProjectId = project.Id, Status = "ToDo", Priority = "Low" });

        var result = await service.AssignUserAsync(task.Id, user.Id);
        Assert.True(result);
    }

    [Fact]
    public async Task AssignUser_NonExistent_ShouldReturnFalse()
    {
        using var context = GetContext();
        var project = new Project { Title = "P1", Description = "D" };
        context.Projects.Add(project);
        await context.SaveChangesAsync();

        var service = new TaskCrudService(context);
        var task = await service.CreateTaskAsync(new TaskItem { Title = "T1", ProjectId = project.Id, Status = "ToDo", Priority = "Low" });

        var result = await service.AssignUserAsync(task.Id, Guid.NewGuid());
        Assert.False(result);
    }
}
