using System.Net.Http;
using System;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net.Http.Headers;
using TaskManagement.Contracts;

namespace TaskManagement.WpfClient;

public class ApiClient
{
    private readonly HttpClient _http;

    public static string CurrentUserToken { get; set; } = string.Empty;
    public static string CurrentUserRole { get; set; } = "User";
    public static string CurrentUserName { get; set; } = "Гость";

    public ApiClient()
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true,
            UseProxy = false,
            AllowAutoRedirect = true
        };
        _http = new HttpClient(handler);
        _http.BaseAddress = new Uri("http://127.0.0.1:5191/api/");

        if (!string.IsNullOrEmpty(CurrentUserToken))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CurrentUserToken);
        }
    }

    public async Task<List<TaskDto>> GetTasksAsync()
    {
        var response = await _http.GetAsync("tasks");
        response.EnsureSuccessStatusCode();
        var tasks = await response.Content.ReadFromJsonAsync<List<TaskDto>>();
        return tasks ?? new List<TaskDto>();
    }

    public async Task CreateTaskAsync(string title, string description, string priority, string projectId, DateTime? dueDate, Guid? assigneeId = null)
    {
        var newTask = new
        {
            title = title,
            description = description,
            status = "ToDo",
            priority = priority,
            projectId = projectId,
            dueDate = dueDate,
            assigneeId = assigneeId
        };

        var response = await _http.PostAsJsonAsync("tasks", newTask);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateTaskAsync(Guid id, TaskDto task)
    {
        var response = await _http.PutAsJsonAsync($"tasks/{id}", new
        {
            title = task.Title,
            description = task.Description,
            status = task.Status,
            priority = task.Priority,
            dueDate = task.DueDate,
            assigneeId = task.AssigneeId
        });
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteTaskAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"tasks/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task AssignUserToTaskAsync(Guid taskId, Guid userId)
    {
        var response = await _http.PutAsJsonAsync($"tasks/{taskId}/assign", new { UserId = userId });
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<ProjectDto>> GetProjectsAsync()
    {
        var response = await _http.GetAsync("projects");
        response.EnsureSuccessStatusCode();
        var projects = await response.Content.ReadFromJsonAsync<List<ProjectDto>>();
        return projects ?? new List<ProjectDto>();
    }

    public async Task CreateProjectAsync(string title, string description)
    {
        var newProject = new
        {
            title = title,
            description = description
        };

        var response = await _http.PostAsJsonAsync("projects", newProject);
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Проект с таким названием уже существует.");
        }
    }

    public async Task UpdateProjectAsync(Guid id, string title, string description)
    {
        var response = await _http.PutAsJsonAsync($"projects/{id}", new { title, description });
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteProjectAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"projects/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        var response = await _http.PostAsJsonAsync("auth/login", new { Username = username, Password = password });

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (result != null)
            {
                CurrentUserRole = result.Role;
                CurrentUserName = result.Username;
                CurrentUserToken = result.Token;
            }
            return true;
        }
        return false;
    }

    public async Task<List<UserDto>> GetUsersAsync()
    {
        var response = await _http.GetAsync("users");
        response.EnsureSuccessStatusCode();
        var users = await response.Content.ReadFromJsonAsync<List<UserDto>>();
        return users ?? new List<UserDto>();
    }

    public async Task CreateUserAsync(string name, string email, string password)
    {
        var response = await _http.PostAsJsonAsync("users", new { Name = name, Email = email, Password = password });
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Ошибка создания пользователя (возможно, логин занят)");
        }
    }

    public async Task DeleteUserAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"users/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<AnalyticsSummaryDto> GetProjectSummaryAsync(Guid projectId)
    {
        var response = await _http.GetAsync($"analytics/project/{projectId}");
        response.EnsureSuccessStatusCode();
        var summary = await response.Content.ReadFromJsonAsync<AnalyticsSummaryDto>();
        return summary ?? new AnalyticsSummaryDto();
    }

    public class LoginResponse
    {
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
