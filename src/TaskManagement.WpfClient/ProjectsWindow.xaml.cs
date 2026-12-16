using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace TaskManagement.WpfClient;

public partial class ProjectsWindow : Window
{
    private readonly ApiClient _apiClient;
    private List<ProjectDto> _allProjects = new List<ProjectDto>();

    public ProjectsWindow()
    {
        InitializeComponent();
        _apiClient = new ApiClient();

        // ПРОВЕРКА РОЛИ: Скрываем кнопки управления для обычных пользователей
        if (ApiClient.CurrentUserRole != "Admin")
        {
            BtnAddProject.Visibility = Visibility.Collapsed;
            BtnEditProject.Visibility = Visibility.Collapsed;
            BtnDeleteProject.Visibility = Visibility.Collapsed;
            BtnManageUsers.Visibility = Visibility.Collapsed;
        }

        Loaded += async (s, e) => await LoadProjectsAsync();
    }

    private async Task LoadProjectsAsync()
    {
        try
        {
            _allProjects = await _apiClient.GetProjectsAsync();
            ApplyProjectFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки проектов: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ApplyProjectFilter()
    {
        if (ProjectSearchTextBox == null || _allProjects == null) return;

        var query = _allProjects.AsQueryable();

        if (!string.IsNullOrWhiteSpace(ProjectSearchTextBox.Text))
        {
            query = query.Where(p => p.Title.Contains(ProjectSearchTextBox.Text, StringComparison.OrdinalIgnoreCase));
        }

        ProjectsListBox.ItemsSource = query.ToList();
    }

    private void ProjectSearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyProjectFilter();
    }

    private async void AddProject_Click(object sender, RoutedEventArgs e)
    {
        var editWindow = new ProjectEditWindow();
        editWindow.Owner = this;

        if (editWindow.ShowDialog() == true)
        {
            try
            {
                await _apiClient.CreateProjectAsync(editWindow.ProjectTitle, editWindow.ProjectDescription);
                await LoadProjectsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private async void EditProject_Click(object sender, RoutedEventArgs e)
    {
        if (ProjectsListBox.SelectedItem is ProjectDto selectedProject)
        {
            var editWindow = new ProjectEditWindow(selectedProject);
            editWindow.Owner = this;

            if (editWindow.ShowDialog() == true)
            {
                try
                {
                    await _apiClient.UpdateProjectAsync(selectedProject.Id, editWindow.ProjectTitle, editWindow.ProjectDescription);
                    await LoadProjectsAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Выберите проект для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async void DeleteProject_Click(object sender, RoutedEventArgs e)
    {
        if (ProjectsListBox.SelectedItem is ProjectDto selectedProject)
        {
            var result = MessageBox.Show($"Вы уверены, что хотите удалить проект \"{selectedProject.Title}\"?\nВсе связанные задачи также будут удалены.",
                             "Подтверждение удаления",
                             MessageBoxButton.YesNo,
                             MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _apiClient.DeleteProjectAsync(selectedProject.Id);
                    await LoadProjectsAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Выберите проект для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void ProjectsListBox_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (ProjectsListBox.SelectedItem is ProjectDto selectedProject)
        {
            var dashboard = new DashboardWindow(selectedProject.Id, selectedProject.Title);
            dashboard.Show();
            this.Close();
        }
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        await LoadProjectsAsync();
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        var loginWindow = new MainWindow();
        loginWindow.Show();
        this.Close();
    }

    private void ManageUsers_Click(object sender, RoutedEventArgs e)
    {
        var usersWindow = new UsersWindow();
        usersWindow.Owner = this;
        usersWindow.ShowDialog();
    }
}
