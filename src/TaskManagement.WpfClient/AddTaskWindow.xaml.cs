using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace TaskManagement.WpfClient;

public partial class AddTaskWindow : Window
{
    public string TaskTitle { get; private set; } = string.Empty;
    public string TaskDescription { get; private set; } = string.Empty;
    public string TaskPriority { get; private set; } = "Medium";
    public Guid SelectedProjectId { get; private set; }
    public DateTime? TaskDueDate { get; private set; }
    public Guid? TaskAssigneeId { get; private set; }

    private readonly ApiClient _apiClient;

    public AddTaskWindow()
    {
        InitializeComponent();
        _apiClient = new ApiClient();
        Loaded += async (s, e) => await LoadUsersAsync();
    }

    private async Task LoadUsersAsync()
    {
        try
        {
            var users = await _apiClient.GetUsersAsync();
            AssigneeComboBox.ItemsSource = users;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public void SetProjectId(Guid projectId)
    {
        SelectedProjectId = projectId;
    }

    private void CreateButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
        {
            MessageBox.Show("Введите название задачи!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        TaskTitle = TitleTextBox.Text;
        TaskDescription = DescriptionTextBox.Text;

        if (DueDatePicker.SelectedDate.HasValue)
        {
            TaskDueDate = DueDatePicker.SelectedDate.Value;
        }

        if (PriorityComboBox.SelectedItem is ComboBoxItem selectedItem)
        {
            TaskPriority = selectedItem.Content.ToString() ?? "Medium";
        }

        if (AssigneeComboBox.SelectedItem is UserDto selectedUser)
        {
            TaskAssigneeId = selectedUser.Id;
        }

        DialogResult = true;
    }
}
