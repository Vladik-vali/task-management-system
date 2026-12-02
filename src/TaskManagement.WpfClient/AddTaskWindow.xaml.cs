using System;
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

    public AddTaskWindow()
    {
        InitializeComponent();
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

        DialogResult = true;
    }
}