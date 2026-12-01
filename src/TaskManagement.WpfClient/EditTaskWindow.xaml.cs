using System;
using System.Windows;
using System.Windows.Controls;
using System.Linq;

namespace TaskManagement.WpfClient;

public partial class EditTaskWindow : Window
{
    public TaskDto UpdatedTask { get; private set; }

    public EditTaskWindow(TaskDto task)
    {
        InitializeComponent();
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

        DialogResult = true;
    }
}