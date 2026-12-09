using System.Windows;

namespace TaskManagement.WpfClient;

public partial class UserEditWindow : Window
{
    public string UserName { get; private set; } = string.Empty;
    public string UserEmail { get; private set; } = string.Empty;
    public string UserPassword { get; private set; } = string.Empty;

    public UserEditWindow()
    {
        InitializeComponent();
    }

    private void CreateButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Password))
        {
            MessageBox.Show("Заполните имя и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        UserName = NameTextBox.Text;
        UserEmail = EmailTextBox.Text;
        UserPassword = PasswordBox.Password;

        DialogResult = true;
    }
}
