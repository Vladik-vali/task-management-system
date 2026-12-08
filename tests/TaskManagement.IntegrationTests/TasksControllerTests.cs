using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Controllers;
using TaskManagement.Api.Data;
using TaskManagement.Contracts.Entities;
using Xunit;

namespace TaskManagement.IntegrationTests;

public class TasksControllerTests
{
    // Вспомогательный метод для создания базы данных в памяти
    private AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateTask_ValidTask_SavesToDatabase()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var controller = new TasksController(context);
        
        var newTask = new TaskItem
        {
            Title = "Тестовая задача",
            Description = "Описание",
            ProjectId = Guid.NewGuid(),
            Status = "ToDo",
            Priority = "High"
        };

        // Act
        var result = await controller.CreateTask(newTask);

        // Assert
        // Проверяем, что вернулся код 201 (Created)
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        
        // Проверяем, что задача действительно сохранилась в БД
        var taskInDb = await context.Tasks.FirstOrDefaultAsync(t => t.Title == "Тестовая задача");
        Assert.NotNull(taskInDb);
        Assert.Equal("ToDo", taskInDb.Status);
    }
}
