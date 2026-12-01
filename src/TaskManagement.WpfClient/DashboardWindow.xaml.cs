using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace TaskManagement.WpfClient;

public partial class DashboardWindow : Window
{
    private readonly ApiClient _apiClient;
    private readonly Guid _currentProjectId;

    public DashboardWindow(Guid projectId, string projectTitle)
    {
        InitializeComponent();
        _apiClient = new ApiClient();
        _currentProjectId = projectId;
        
        // Устанавливаем заголовок с названием проекта
        HeaderText.Text = $"Задачи проекта: {projectTitle}";
        
        Loaded += async (s, e) => await LoadTasksAsync();
    }

    private async Task LoadTasksAsync()
    {
        try
        {
            // Получаем все задачи из API
            var allTasks = await _apiClient.GetTasksAsync();
            
            // Фильтруем задачи: показываем только те, что принадлежат текущему проекту
            var filteredTasks = allTasks.Where(t => t.ProjectId == _currentProjectId).ToList();
            
            TasksListBox.ItemsSource = filteredTasks;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void AddTask_Click(object sender, RoutedEventArgs e)
    {
        var addWindow = new AddTaskWindow();
        addWindow.Owner = this;
        
        // Передаем ID проекта в окно добавления, чтобы не спрашивать его
        addWindow.SetProjectId(_currentProjectId);

        if (addWindow.ShowDialog() == true)
        {
            try
            {
                await _apiClient.CreateTaskAsync(addWindow.TaskTitle, addWindow.TaskDescription, addWindow.TaskPriority, _currentProjectId.ToString());
                await LoadTasksAsync(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private async void EditTask_Click(object sender, RoutedEventArgs e)
    {
        if (TasksListBox.SelectedItem is TaskDto selectedTask)
        {
            var editWindow = new EditTaskWindow(selectedTask);
            editWindow.Owner = this;

            if (editWindow.ShowDialog() == true)
            {
                try
                {
                    await _apiClient.UpdateTaskAsync(selectedTask.Id, editWindow.UpdatedTask);
                    await LoadTasksAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Пожалуйста, выберите задачу для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async void DeleteTask_Click(object sender, RoutedEventArgs e)
    {
        if (TasksListBox.SelectedItem is TaskDto selectedTask)
        {
            var result = MessageBox.Show($"Вы уверены, что хотите удалить задачу \"{selectedTask.Title}\"?", 
                                         "Подтверждение удаления", 
                                         MessageBoxButton.YesNo, 
                                         MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _apiClient.DeleteTaskAsync(selectedTask.Id);
                    await LoadTasksAsync(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Пожалуйста, выберите задачу для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void BackToProjects_Click(object sender, RoutedEventArgs e)
    {
        // Возвращаемся к списку проектов
        var projectsWindow = new ProjectsWindow();
        projectsWindow.Show();
        this.Close();
    }
}
