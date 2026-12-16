using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace TaskManagement.WpfClient;

public partial class DashboardWindow : Window
{
    private readonly ApiClient _apiClient;
    private readonly Guid _currentProjectId;
    private List<TaskDto> _currentProjectTasks = new List<TaskDto>();

    public DashboardWindow(Guid projectId, string projectTitle)
    {
        InitializeComponent();
        _apiClient = new ApiClient();
        _currentProjectId = projectId;

        HeaderText.Text = $"Задачи проекта: {projectTitle}";

        // Для не-админов: скрываем "Добавить" и "Удалить", а "Редактировать" переименовываем
        if (ApiClient.CurrentUserRole != "Admin")
        {
            BtnAddTask.Visibility = Visibility.Collapsed;
            BtnDeleteTask.Visibility = Visibility.Collapsed;
            BtnEditTask.Content = "Изменить статус";
        }

        Loaded += async (s, e) =>
        {
            await LoadUsersForFilterAsync();
            await LoadTasksAsync();
        };
    }

    private async Task LoadUsersForFilterAsync()
    {
        try
        {
            var users = await _apiClient.GetUsersAsync();
            AssigneeFilterComboBox.Items.Clear();
            AssigneeFilterComboBox.Items.Add(new ComboBoxItem { Content = "Все исполнители", IsSelected = true });
            foreach (var user in users)
            {
                AssigneeFilterComboBox.Items.Add(new ComboBoxItem { Content = user.Name, Tag = user.Id });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки исполнителей: {ex.Message}");
        }
    }

    private async Task LoadTasksAsync()
    {
        try
        {
            var allTasks = await _apiClient.GetTasksAsync();
            _currentProjectTasks = allTasks.Where(t => t.ProjectId == _currentProjectId).ToList();

            // Подтягиваем имена исполнителей
            var users = await _apiClient.GetUsersAsync();
            foreach (var task in _currentProjectTasks)
            {
                if (task.AssigneeId.HasValue)
                {
                    var user = users.FirstOrDefault(u => u.Id == task.AssigneeId.Value);
                    task.AssigneeName = user?.Name ?? "Не назначен";
                }
                else
                {
                    task.AssigneeName = "Не назначен";
                }
            }

            // Сценарий обычного пользователя: показываем только его задачи
            if (ApiClient.CurrentUserRole != "Admin")
            {
                _currentProjectTasks = _currentProjectTasks.Where(t => t.AssigneeName == ApiClient.CurrentUserName).ToList();
            }

            ApplyFilters();
            await UpdateStatsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task UpdateStatsAsync()
    {
        try
        {
            var analytics = await _apiClient.GetProjectAnalyticsAsync(_currentProjectId);
            ProjectStatsText.Text = $"Всего задач: {analytics.TotalTasks} | Выполнено: {analytics.DoneTasks} | В работе: {analytics.InProgressTasks} | Просрочено: {analytics.OverdueTasks} | Выполнение: {analytics.CompletionPercentage}%";
        }
        catch
        {
            // Fallback: считаем локально
            int total = _currentProjectTasks.Count;
            int done = _currentProjectTasks.Count(t => t.Status == "Done");
            int inProgress = _currentProjectTasks.Count(t => t.Status == "InProgress");
            ProjectStatsText.Text = $"Всего задач: {total} | Выполнено: {done} | В работе: {inProgress}";
        }
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
    private void StatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
    private void AssigneeFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
    private void PriorityFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
    private void DueDateFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

    private void TasksListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (TasksListBox.SelectedItem is TaskDto selectedTask)
        {
            TaskDescriptionText.Text = string.IsNullOrWhiteSpace(selectedTask.Description)
                ? "Описание отсутствует"
                : selectedTask.Description;
        }
        else
        {
            TaskDescriptionText.Text = "Выберите задачу, чтобы увидеть описание...";
        }
    }

    private void ApplyFilters()
    {
        if (_currentProjectTasks == null || SearchTextBox == null || StatusFilterComboBox == null || AssigneeFilterComboBox == null) return;

        var query = _currentProjectTasks.AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
            query = query.Where(t => t.Title.Contains(SearchTextBox.Text, StringComparison.OrdinalIgnoreCase));

        if (StatusFilterComboBox.SelectedItem is ComboBoxItem selectedStatusItem)
        {
            string statusText = selectedStatusItem.Content.ToString() ?? "Все статусы";
            if (statusText != "Все статусы")
                query = query.Where(t => t.Status == statusText);
        }

        if (AssigneeFilterComboBox.SelectedItem is ComboBoxItem selectedAssigneeItem)
        {
            string assigneeText = selectedAssigneeItem.Content.ToString() ?? "Все исполнители";
            if (assigneeText != "Все исполнители" && selectedAssigneeItem.Tag is Guid assigneeId)
                query = query.Where(t => t.AssigneeId == assigneeId);
        }

        if (PriorityFilterComboBox.SelectedItem is ComboBoxItem selectedPriorityItem)
        {
            string priorityText = selectedPriorityItem.Content.ToString() ?? "Все приоритеты";
            if (priorityText != "Все приоритеты")
                query = query.Where(t => t.Priority == priorityText);
        }

        if (DueDateFilterComboBox.SelectedItem is ComboBoxItem selectedDueItem)
        {
            string dueText = selectedDueItem.Content.ToString() ?? "Все сроки";
            var now = DateTime.UtcNow;

            if (dueText == "Просроченные")
                query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value < now);
            else if (dueText == "На этой неделе")
                query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value <= now.AddDays(7));
            else if (dueText == "Без срока")
                query = query.Where(t => !t.DueDate.HasValue);
        }

        var result = query.ToList();
        TasksListBox.ItemsSource = result;
    }

    private async void AddTask_Click(object sender, RoutedEventArgs e)
    {
        var addWindow = new AddTaskWindow();
        addWindow.Owner = this;
        addWindow.SetProjectId(_currentProjectId);

        if (addWindow.ShowDialog() == true)
        {
            try
            {
                await _apiClient.CreateTaskAsync(
                    addWindow.TaskTitle,
                    addWindow.TaskDescription,
                    addWindow.TaskPriority,
                    _currentProjectId.ToString(),
                    addWindow.TaskDueDate,
                    addWindow.TaskAssigneeId);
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
        var projectsWindow = new ProjectsWindow();
        projectsWindow.Show();
        this.Close();
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        await LoadTasksAsync();
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        var loginWindow = new MainWindow();
        loginWindow.Show();
        this.Close();
    }
}
