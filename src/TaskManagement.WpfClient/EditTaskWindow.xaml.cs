using System;
using System.Windows;
using System.Windows.Controls;

namespace TaskManagement.WpfClient;

public partial class EditTaskWindow : Window
{
    public TaskDto UpdatedTask { get; private set; }

    private readonly ApiClient _apiClient;

    public EditTaskWindow(TaskDto task)
    {
        InitializeComponent();
        _apiClient = new ApiClient();
        UpdatedTask = task;

        // Заполняем поля текущими значениями
        TitleTextBox.Text = task.Title;
        DescriptionTextBox.Text = task.Description;

        // Устанавливаем выбранный статус
        foreach (ComboBoxItem item in StatusComboBox.Items)
        {
            if (item.Content.ToString() == task.Status)
            {
                StatusComboBox.SelectedItem = item;
                break;
            }
        }

        // Устанавливаем выбранный приоритет
        foreach (ComboBoxItem item in PriorityComboBox.Items)
        {
            if (item.Content.ToString() == task.Priority)
            {
                PriorityComboBox.SelectedItem = item;
                break;
            }
        }

        // Загружаем список пользователей для выбора исполнителя
        Loaded += async (s, e) => await LoadUsersAsync(task.AssigneeId);
    }

    private async System.Threading.Tasks.Task LoadUsersAsync(Guid? currentAssigneeId)
    {
        try
        {
            var users = await _apiClient.GetUsersAsync();
            AssigneeComboBox.ItemsSource = users;

            if (currentAssigneeId.HasValue)
            {
                // Находим текущего исполнителя в списке и выбираем его
                foreach (UserDto user in users)
                {
                    if (user.Id == currentAssigneeId.Value)
                    {
                        AssigneeComboBox.SelectedItem = user;
                        break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}");
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
        {
            MessageBox.Show("Введите название задачи!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        UpdatedTask.Title = TitleTextBox.Text;
        UpdatedTask.Description = DescriptionTextBox.Text;
        UpdatedTask.Status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "ToDo";
        UpdatedTask.Priority = (PriorityComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Medium";

        // Сохраняем выбранного исполнителя
        if (AssigneeComboBox.SelectedItem is UserDto selectedUser)
        {
            UpdatedTask.AssigneeId = selectedUser.Id;
        }
        else
        {
            UpdatedTask.AssigneeId = null;
        }

        DialogResult = true;
    }
}
