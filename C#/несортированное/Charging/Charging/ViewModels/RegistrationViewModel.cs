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
    public class RegistrationViewModel : BaseViewModel
    {
        public ICommand RegisterCommand { get; }
        public ICommand CancelCommand { get; }

        public RegistrationViewModel()
        {
            RegisterCommand = new RelayCommand(Register);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void Register(object parameter)
        {
            var passwordBox = parameter as PasswordBox;
            var window = Application.Current.Windows.OfType<RegistrationWindow>().FirstOrDefault();

            if (passwordBox == null || window == null) return;

            var usernameBox = window.FindName("UsernameBox") as TextBox;
            var username = usernameBox?.Text ?? string.Empty;
            var password = passwordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            using (var db = new AppDbContext())
            {
                if (db.Users.Any(u => u.Username == username))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует");
                    return;
                }

                db.Users.Add(new User
                {
                    Username = username,
                    Password = password,
                    Role = "User"
                });
                db.SaveChanges();
            }

            new LoginWindow().Show();
            window.Close();
        }

        private void Cancel(object parameter)
        {
            new LoginWindow().Show();
            if (Application.Current.Windows.Count > 0)
            {
                Application.Current.Windows[0].Close();
            }
        }
    }
}