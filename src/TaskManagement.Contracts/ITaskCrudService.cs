using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Contracts.Entities;

namespace TaskManagement.Contracts;

public interface ITaskCrudService
{
    Task<IEnumerable<TaskItem>> GetTasksAsync(Guid? assigneeId = null);
    Task<TaskItem?> GetTaskByIdAsync(Guid id);
    Task<TaskItem> CreateTaskAsync(TaskItem task);
    Task<bool> UpdateTaskAsync(Guid id, TaskItem updatedTask);
    Task<bool> DeleteTaskAsync(Guid id);
    Task<bool> AssignUserAsync(Guid taskId, Guid userId);
    Task<bool> IsUserAssigneeAsync(Guid taskId, string userName);
}
