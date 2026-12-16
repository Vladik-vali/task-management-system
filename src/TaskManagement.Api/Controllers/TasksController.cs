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
    public async Task<ActionResult<TaskItem>> CreateTask([FromBody] CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description ?? string.Empty,
            Status = request.Status,
            Priority = request.Priority,
            DueDate = request.DueDate,
            ProjectId = request.ProjectId,
            AssigneeId = request.AssigneeId
        };
        var created = await _taskService.CreateTaskAsync(task);
        return CreatedAtAction(nameof(GetTasks), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(Guid id, [FromBody] UpdateTaskRequest request)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null) return NotFound();

        // Получаем роль и имя текущего пользователя из JWT
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        var userName = User.Identity?.Name;

        if (role != "Admin")
        {
            // Обычный пользователь может менять только статус и только своей задачи
            var isAssignee = task.AssigneeId.HasValue &&
                await _taskService.IsUserAssigneeAsync(task.Id, userName); // нужно добавить метод

            if (!isAssignee)
                return Forbid();

            // Разрешаем менять только статус
            task.Status = request.Status;
            var result = await _taskService.UpdateTaskAsync(id, task);
            return result ? NoContent() : NotFound();
        }

        // Админ может менять всё
        task.Title = request.Title;
        task.Description = request.Description ?? string.Empty;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.AssigneeId = request.AssigneeId;

        var updateResult = await _taskService.UpdateTaskAsync(id, task);
        return updateResult ? NoContent() : NotFound();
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
