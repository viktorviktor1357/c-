using Charging.Commands;
using Charging.Database;
using Charging.Models;
using Charging.Views;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Charging.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _username;
        public string Username
        {
            get { return _username; }
            set { SetField(ref _username, value); }
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(Login);
            RegisterCommand = new RelayCommand(Register);
        }

        private void Login(object parameter)
        {
            var passwordBox = parameter as PasswordBox;
            if (passwordBox == null) return;

            using (var db = new AppDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Username == Username && u.Password == passwordBox.Password);

                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль");
                    return;
                }

                Window dashboard;
                if (user.Role == "Admin")
                {
                    dashboard = new AdminDashboardWindow();
                }
                else
                {
                    dashboard = new UserDashboardWindow();
                }

                if (Application.Current.Windows.Count > 0)
                {
                    Application.Current.Windows[0].Close();
                }
                dashboard.Show();
            }
        }

        private void Register(object parameter)
        {
            var registerWindow = new RegistrationWindow();
            if (Application.Current.Windows.Count > 0)
            {
                Application.Current.Windows[0].Close();
            }
            registerWindow.Show();
        }
    }
}