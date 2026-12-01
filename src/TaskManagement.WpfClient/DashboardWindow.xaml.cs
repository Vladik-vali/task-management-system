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
    private readonly string _defaultProjectId = "9c52ee07-08fc-4951-ba5f-624b8eb5a809";

    public DashboardWindow()
    {
        InitializeComponent();
        _apiClient = new ApiClient();
        Loaded += async (s, e) => await LoadTasksAsync();
    }

    private async Task LoadTasksAsync()
    {
        try
        {
            var tasks = await _apiClient.GetTasksAsync();
            // Теперь привязываем данные к ListBox, а не к DataGrid
            TasksListBox.ItemsSource = tasks;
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

        if (addWindow.ShowDialog() == true)
        {
            try
            {
                await _apiClient.CreateTaskAsync(addWindow.TaskTitle, addWindow.TaskDescription, addWindow.TaskPriority, _defaultProjectId);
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
        // Теперь проверяем SelectedItem у ListBox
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
}
