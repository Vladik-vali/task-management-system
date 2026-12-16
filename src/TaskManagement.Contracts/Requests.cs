using System;
using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Contracts;

public class CreateTaskRequest
{
    [Required(ErrorMessage = "Название задачи обязательно.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 200 символов.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Статус обязателен.")]
    [RegularExpression("^(ToDo|InProgress|Done)$", ErrorMessage = "Недопустимый статус.")]
    public string Status { get; set; } = "ToDo";

    [Required(ErrorMessage = "Приоритет обязателен.")]
    [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Недопустимый приоритет.")]
    public string Priority { get; set; } = "Medium";

    public DateTime? DueDate { get; set; }

    [Required(ErrorMessage = "Проект обязателен.")]
    public Guid ProjectId { get; set; }

    public Guid? AssigneeId { get; set; }
}

public class UpdateTaskRequest
{
    [Required(ErrorMessage = "Название задачи обязательно.")]
    [StringLength(200, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    [RegularExpression("^(ToDo|InProgress|Done)$")]
    public string Status { get; set; } = "ToDo";

    [Required]
    [RegularExpression("^(Low|Medium|High)$")]
    public string Priority { get; set; } = "Medium";

    public DateTime? DueDate { get; set; }
    public Guid? AssigneeId { get; set; }
}

public class CreateProjectRequest
{
    [Required(ErrorMessage = "Название проекта обязательно.")]
    [StringLength(100, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}

public class CreateUserRequest
{
    [Required(ErrorMessage = "Логин обязателен.")]
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email обязателен.")]
    [EmailAddress(ErrorMessage = "Некорректный формат email.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Пароль обязателен.")]
    [StringLength(100, MinimumLength = 5)]
    public string Password { get; set; } = string.Empty;
}
