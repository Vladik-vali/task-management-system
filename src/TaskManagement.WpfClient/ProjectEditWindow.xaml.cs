using System;
using System.Windows;

namespace TaskManagement.WpfClient;

public partial class ProjectEditWindow : Window
{
    public string ProjectTitle { get; private set; }
    public string ProjectDescription { get; private set; }

    public ProjectEditWindow(ProjectDto existingProject = null)
    {
        InitializeComponent();
        
        if (existingProject != null)
        {
            // Если передали проект, значит это редактирование
            TitleTextBox.Text = existingProject.Title;
            DescriptionTextBox.Text = existingProject.Description;
            this.Title = "Редактировать проект";
        }
        else
        {
            this.Title = "Новый проект";
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
        {
            MessageBox.Show("Введите название проекта!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        ProjectTitle = TitleTextBox.Text;
        ProjectDescription = DescriptionTextBox.Text;
        DialogResult = true;
    }
}