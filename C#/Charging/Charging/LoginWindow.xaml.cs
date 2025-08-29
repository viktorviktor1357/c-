using System.Windows;
using System.Windows.Navigation;

namespace Charging
{
    public partial class LoginWindow : Window
    {
        private readonly DataService _dataService = new DataService();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var username = UsernameTextBox.Text;
            var password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var user = _dataService.Authenticate(username, password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Window dashboard;
            if (user.Role == "Admin")
            {
                dashboard = new AdminDashboardWindow(user);
            }
            else
            {
                dashboard = new UserDashboardWindow(user);
            }

            dashboard.Show();
            this.Close();
        }

        private void RegisterHyperlink_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new AddUserWindow();
            registerWindow.ShowDialog();
        }
    }
}