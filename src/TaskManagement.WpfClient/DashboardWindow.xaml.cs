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
    private readonly string _defaultProjectId = "b881d9d0-adbf-40e7-bad2-81d75868c60f";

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
            TasksDataGrid.ItemsSource = tasks;
        }
        catch (Exception ex)
        {
            // Показываем реальную ошибку сети или сервера!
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
                await LoadTasksAsync(); // Обновляем таблицу
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
