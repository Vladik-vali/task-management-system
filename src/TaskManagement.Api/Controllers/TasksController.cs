using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Contracts;
using TaskManagement.Contracts.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace TaskManagement.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;

    public TasksController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks([FromQuery] Guid? assigneeId = null)
    {
        var query = _context.Tasks.AsQueryable();

        if (assigneeId.HasValue)
        {
            query = query.Where(t => t.AssigneeId == assigneeId.Value);
        }

        return await query.ToListAsync();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<TaskItem>> CreateTask(TaskItem task)
    {
        if (task.Id == Guid.Empty)
            task.Id = Guid.NewGuid();

        if (task.DueDate.HasValue)
        {
            task.DueDate = DateTime.SpecifyKind(task.DueDate.Value, DateTimeKind.Utc);
        }

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTasks), new { id = task.Id }, task);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(Guid id, TaskItem updatedTask)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return NotFound();
        }

        task.Title = updatedTask.Title;
        task.Description = updatedTask.Description;
        task.Status = updatedTask.Status;
        task.Priority = updatedTask.Priority;
        task.AssigneeId = updatedTask.AssigneeId;

        if (updatedTask.DueDate.HasValue)
        {
            task.DueDate = DateTime.SpecifyKind(updatedTask.DueDate.Value, DateTimeKind.Utc);
        }
        else
        {
            task.DueDate = null;
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // --- МЕТОД ДЛЯ НАЗНАЧЕНИЯ ИСПОЛНИТЕЛЯ ---
    [HttpPut("{id}/assign")]
    public async Task<IActionResult> AssignUser(Guid id, [FromBody] AssignTaskRequest request)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return NotFound();
        }

        // Проверка, что пользователь существует
        var user = await _context.Users.FindAsync(request.UserId);
        if (user == null)
        {
            return BadRequest(new { message = "Пользователь не найден" });
        }

        task.AssigneeId = request.UserId;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(Guid id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return NotFound();
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
