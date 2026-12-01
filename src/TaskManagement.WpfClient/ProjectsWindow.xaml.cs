using System;
using System.Windows;
using System.Threading.Tasks;

namespace TaskManagement.WpfClient;

public partial class ProjectsWindow : Window
{
    private readonly ApiClient _apiClient;

    public ProjectsWindow()
    {
        InitializeComponent();
        _apiClient = new ApiClient();
        // При запуске окна загружаем список проектов
        Loaded += async (s, e) => await LoadProjectsAsync();
    }

    private async Task LoadProjectsAsync()
    {
        try
        {
            var projects = await _apiClient.GetProjectsAsync();
            ProjectsListBox.ItemsSource = projects;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки проектов: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void AddProject_Click(object sender, RoutedEventArgs e)
    {
        // Открываем окно создания проекта
        var editWindow = new ProjectEditWindow();
        editWindow.Owner = this;

        if (editWindow.ShowDialog() == true)
        {
            try
            {
                await _apiClient.CreateProjectAsync(editWindow.ProjectTitle, editWindow.ProjectDescription);
                await LoadProjectsAsync(); // Обновляем список
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private async void EditProject_Click(object sender, RoutedEventArgs e)
    {
        // Проверяем, выбран ли проект
        if (ProjectsListBox.SelectedItem is ProjectDto selectedProject)
        {
            // Открываем окно редактирования, передавая текущие данные
            var editWindow = new ProjectEditWindow(selectedProject);
            editWindow.Owner = this;

            if (editWindow.ShowDialog() == true)
            {
                try
                {
                    await _apiClient.UpdateProjectAsync(selectedProject.Id, editWindow.ProjectTitle, editWindow.ProjectDescription);
                    await LoadProjectsAsync(); // Обновляем список
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Пожалуйста, выберите проект для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async void DeleteProject_Click(object sender, RoutedEventArgs e)
    {
        if (ProjectsListBox.SelectedItem is ProjectDto selectedProject)
        {
            var result = MessageBox.Show($"Вы уверены, что хотите удалить проект \"{selectedProject.Title}\"?\nВсе задачи внутри него также будут удалены.", 
                                         "Подтверждение удаления", 
                                         MessageBoxButton.YesNo, 
                                         MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _apiClient.DeleteProjectAsync(selectedProject.Id);
                    await LoadProjectsAsync(); // Обновляем список
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка API", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Пожалуйста, выберите проект для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void ProjectsListBox_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        // При двойном клике на проект открываем окно задач
        if (ProjectsListBox.SelectedItem is ProjectDto selectedProject)
        {
            var dashboard = new DashboardWindow(selectedProject.Id, selectedProject.Title);
            dashboard.Show();
            this.Close(); // Закрываем текущее окно проектов
        }
    }
}