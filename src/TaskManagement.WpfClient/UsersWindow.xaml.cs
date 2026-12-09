using System;
using System.Collections.Generic;
using System.Windows;
using System.Threading.Tasks;

namespace TaskManagement.WpfClient;

public partial class UsersWindow : Window
{
    private readonly ApiClient _apiClient;

    public UsersWindow()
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
            UsersListBox.ItemsSource = users;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}");
        }
    }

    private async void AddUser_Click(object sender, RoutedEventArgs e)
    {
        var editWindow = new UserEditWindow();
        editWindow.Owner = this;

        if (editWindow.ShowDialog() == true)
        {
            try
            {
                await _apiClient.CreateUserAsync(editWindow.UserName, editWindow.UserEmail, editWindow.UserPassword);
                await LoadUsersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}");
            }
        }
    }

    private async void DeleteUser_Click(object sender, RoutedEventArgs e)
    {
        if (UsersListBox.SelectedItem is UserDto selectedUser)
        {
            if (selectedUser.Role == "Admin")
            {
                MessageBox.Show("Нельзя удалить администратора.");
                return;
            }

            var result = MessageBox.Show($"Удалить сотрудника {selectedUser.Name}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _apiClient.DeleteUserAsync(selectedUser.Id);
                    await LoadUsersAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }
        else
        {
            MessageBox.Show("Выберите сотрудника для удаления.");
        }
    }
}
