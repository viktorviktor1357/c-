using Charging.Model;
using System.Windows;
using System.Windows.Controls;

namespace Charging
{
    public partial class AdminDashboardWindow : Window
    {
        private readonly DataService _dataService = new DataService();
        private readonly User _currentUser;

        public AdminDashboardWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            ShowEquipmentView();
        }

        #region View Navigation Methods

        private void ShowEquipmentView()
        {
            CurrentView.Content = new EquipmentView(_dataService);
            CurrentViewTitle.Text = "Оборудование";
            AddButton.Visibility = Visibility.Visible;
        }

        private void ShowCategoriesView()
        {
            CurrentView.Content = new CategoriesView(_dataService);
            CurrentViewTitle.Text = "Категории";
            AddButton.Visibility = Visibility.Visible;
        }

        private void ShowUsersView()
        {
            CurrentView.Content = new UsersView(_dataService);
            CurrentViewTitle.Text = "Пользователи";
            AddButton.Visibility = Visibility.Visible;
        }

        private void ShowReportsView()
        {
            CurrentView.Content = new ReportsView(_dataService);
            CurrentViewTitle.Text = "Отчеты";
            AddButton.Visibility = Visibility.Collapsed;
        }

        #endregion

        #region Button Click Handlers

        private void ShowEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            ShowEquipmentView();
        }

        private void ShowCategoriesButton_Click(object sender, RoutedEventArgs e)
        {
            ShowCategoriesView();
        }

        private void ShowUsersButton_Click(object sender, RoutedEventArgs e)
        {
            ShowUsersView();
        }

        private void ShowReportsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowReportsView();
        }

        private void ExportToPdfButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Экспорт в PDF будет реализован в будущем",
                          "Информация",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        private void ExportToExcelButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Экспорт в Excel будет реализован в будущем",
                          "Информация",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void AddItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentView.Content is EquipmentView)
            {
                var window = new AddEquipmentWindow(_dataService);
                if (window.ShowDialog() == true)
                {
                    ShowEquipmentView();
                }
            }
            else if (CurrentView.Content is CategoriesView)
            {
                var window = new AddCategoryWindow(_dataService);
                if (window.ShowDialog() == true)
                {
                    ShowCategoriesView();
                }
            }
            else if (CurrentView.Content is UsersView)
            {
                var window = new AddUserWindow();
                if (window.ShowDialog() == true)
                {
                    ShowUsersView();
                }
            }
        }

        #endregion
    }
}