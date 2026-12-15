using Microsoft.AspNetCore.Mvc;
using TaskManagement.Contracts;
using TaskManagement.Contracts.Entities;
using Microsoft.AspNetCore.Authorization;

namespace TaskManagement.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskCrudService _taskService;

    public TasksController(ITaskCrudService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks([FromQuery] Guid? assigneeId = null)
    {
        return Ok(await _taskService.GetTasksAsync(assigneeId));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<TaskItem>> CreateTask(TaskItem task)
    {
        var created = await _taskService.CreateTaskAsync(task);
        return CreatedAtAction(nameof(GetTasks), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(Guid id, TaskItem updatedTask)
    {
        var result = await _taskService.UpdateTaskAsync(id, updatedTask);
        return result ? NoContent() : NotFound();
    }

    [HttpPut("{id}/assign")]
    public async Task<IActionResult> AssignUser(Guid id, [FromBody] AssignTaskRequest request)
    {
        var result = await _taskService.AssignUserAsync(id, request.UserId);
        return result ? NoContent() : BadRequest(new { message = "Задача или пользователь не найдены" });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(Guid id)
    {
        var result = await _taskService.DeleteTaskAsync(id);
        return result ? NoContent() : NotFound();
    }
}
