using Charging.Model;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Charging
{
    public partial class UsersView : UserControl
    {
        private readonly DataService _dataService;

        public UsersView(DataService dataService)
        {
            InitializeComponent();
            _dataService = dataService;
            LoadUsers();
        }

        private void LoadUsers()
        {
            var users = _dataService.GetUsers();
            UsersDataGrid.ItemsSource = users;
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is User user)
            {
                // Implement edit functionality
                MessageBox.Show($"Редактирование пользователя: {user.Username}", "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is User user)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить пользователя {user.Username}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    // Implement delete functionality
                    MessageBox.Show($"Пользователь {user.Username} удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadUsers();
                }
            }
        }
    }
}