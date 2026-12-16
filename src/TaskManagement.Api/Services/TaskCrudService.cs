using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Contracts;
using TaskManagement.Contracts.Entities;

namespace TaskManagement.Api.Services;

public class TaskCrudService : ITaskCrudService
{
    private readonly AppDbContext _context;

    public TaskCrudService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskItem>> GetTasksAsync(Guid? assigneeId = null)
    {
        var query = _context.Tasks.AsQueryable();
        if (assigneeId.HasValue)
            query = query.Where(t => t.AssigneeId == assigneeId.Value);
        return await query.ToListAsync();
    }

    public async Task<TaskItem?> GetTaskByIdAsync(Guid id)
    {
        return await _context.Tasks.FindAsync(id);
    }

    public async Task<TaskItem> CreateTaskAsync(TaskItem task)
    {
        // Проверка существования проекта
        var projectExists = await _context.Projects.AnyAsync(p => p.Id == task.ProjectId);
        if (!projectExists)
            throw new InvalidOperationException("Проект не найден.");

        // Проверка существования исполнителя
        if (task.AssigneeId.HasValue)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == task.AssigneeId.Value);
            if (!userExists)
                throw new InvalidOperationException("Исполнитель не найден.");
        }

        if (task.Id == Guid.Empty)
            task.Id = Guid.NewGuid();

        if (task.DueDate.HasValue)
            task.DueDate = DateTime.SpecifyKind(task.DueDate.Value, DateTimeKind.Utc);

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<bool> UpdateTaskAsync(Guid id, TaskItem updatedTask)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return false;

        // ПРАВИЛА ПЕРЕХОДА СТАТУСОВ
        if (task.Status != updatedTask.Status)
        {
            var allowed = (task.Status, updatedTask.Status) switch
            {
                ("ToDo", "InProgress") => true,
                ("InProgress", "Done") => true,
                ("InProgress", "ToDo") => true,
                ("Done", "ToDo") => true,
                _ => false
            };
            if (!allowed)
                throw new InvalidOperationException($"Недопустимый переход статуса: {task.Status} → {updatedTask.Status}");
        }

        task.Title = updatedTask.Title;
        task.Description = updatedTask.Description;
        task.Status = updatedTask.Status;
        task.Priority = updatedTask.Priority;
        task.AssigneeId = updatedTask.AssigneeId;

        if (updatedTask.DueDate.HasValue)
            task.DueDate = DateTime.SpecifyKind(updatedTask.DueDate.Value, DateTimeKind.Utc);
        else
            task.DueDate = null;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsUserAssigneeAsync(Guid taskId, string userName)
    {
        var task = await _context.Tasks.FindAsync(taskId);
        if (task == null || !task.AssigneeId.HasValue) return false;

        var user = await _context.Users.FindAsync(task.AssigneeId.Value);
        return user != null && user.Name == userName;
    }

    public async Task<bool> DeleteTaskAsync(Guid id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AssignUserAsync(Guid taskId, Guid userId)
    {
        var task = await _context.Tasks.FindAsync(taskId);
        if (task == null) return false;

        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        task.AssigneeId = userId;
        await _context.SaveChangesAsync();
        return true;
    }
}
