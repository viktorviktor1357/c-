using Charging.Model;
using System.Windows;

namespace Charging
{
    public partial class AddUserWindow : Window
    {
        private readonly DataService _dataService = new DataService();

        public AddUserWindow()
        {
            InitializeComponent();
            RoleComboBox.Items.Add("Admin");
            RoleComboBox.Items.Add("User");
            RoleComboBox.SelectedIndex = 1;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password) ||
                RoleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var user = new User
            {
                Username = UsernameTextBox.Text,
                Password = PasswordBox.Password,
                Role = RoleComboBox.SelectedItem.ToString()
            };

            _dataService.AddUser(user);
            this.DialogResult = true;
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}