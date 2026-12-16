using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.Services;
using TaskManagement.Contracts.Entities;
using Xunit;

namespace TaskManagement.UnitTests;

public class ProjectServiceTests
{
    private AppDbContext GetContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateProject_ValidData_ShouldReturnProject()
    {
        using var context = GetContext();
        var service = new ProjectService(context);
        var project = new Project { Title = "Test", Description = "Desc" };

        var result = await service.CreateProjectAsync(project);

        Assert.NotNull(result);
        Assert.Equal("Test", result.Title);
        Assert.NotEqual(Guid.Empty, result.Id);
    }

    [Fact]
    public async Task CreateProject_DuplicateTitle_ShouldThrow()
    {
        using var context = GetContext();
        var service = new ProjectService(context);
        await service.CreateProjectAsync(new Project { Title = "Dup", Description = "1" });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateProjectAsync(new Project { Title = "Dup", Description = "2" }));
    }

    [Fact]
    public async Task UpdateProject_NonExistent_ShouldReturnFalse()
    {
        using var context = GetContext();
        var service = new ProjectService(context);
        var result = await service.UpdateProjectAsync(Guid.NewGuid(), new Project { Title = "X" });
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteProject_NonExistent_ShouldReturnFalse()
    {
        using var context = GetContext();
        var service = new ProjectService(context);
        var result = await service.DeleteProjectAsync(Guid.NewGuid());
        Assert.False(result);
    }
}
