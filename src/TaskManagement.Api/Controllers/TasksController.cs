using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Contracts.Entities;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;

    public TasksController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/tasks
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks()
    {
        // Возвращаем все задачи из базы данных
        return await _context.Tasks.ToListAsync();
    }

    // POST: api/tasks
    [HttpPost]
    public async Task<ActionResult<TaskItem>> CreateTask(TaskItem task)
    {
        // Генерируем ID, если он не передан
        if (task.Id == Guid.Empty)
            task.Id = Guid.NewGuid();

        // Добавляем задачу в БД и сохраняем изменения
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        // Возвращаем созданную задачу
        return CreatedAtAction(nameof(GetTasks), new { id = task.Id }, task);
    }
}
