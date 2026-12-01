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
            Console.WriteLine("Попытка подключения к API...");
            var tasks = await _apiClient.GetTasksAsync();
            TasksDataGrid.ItemsSource = tasks;
            Console.WriteLine($"Успешно загружено {tasks.Count} задач.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ОШИБКА: {ex.Message}");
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
