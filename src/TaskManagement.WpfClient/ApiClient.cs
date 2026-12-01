using System.Net.Http;
using System;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace TaskManagement.WpfClient;

public class ApiClient
{
    private readonly HttpClient _http;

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
    }

    public async Task<List<TaskDto>> GetTasksAsync()
    {
        var response = await _http.GetAsync("tasks");
        response.EnsureSuccessStatusCode();
        var tasks = await response.Content.ReadFromJsonAsync<List<TaskDto>>();
        return tasks ?? new List<TaskDto>();
    }

    public async Task CreateTaskAsync(string title, string description, string priority, string projectId)
    {
        var newTask = new
        {
            title = title,
            description = description,
            status = "ToDo",
            priority = priority,
            projectId = projectId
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
            dueDate = task.DueDate
        });
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteTaskAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"tasks/{id}");
        response.EnsureSuccessStatusCode();
    }
}