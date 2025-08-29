using Charging.Model;
using System.Windows;
using System.Windows.Controls;

namespace Charging
{
    public partial class UserDashboardWindow : Window
    {
        private readonly DataService _dataService = new DataService();
        private readonly User _currentUser;

        public UserDashboardWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            ShowChargeHistoryView();
        }

        #region View Navigation Methods

        private void ShowChargeHistoryView()
        {
            CurrentView.Content = new ChargeHistoryView(_dataService, _currentUser.Id);
            CurrentViewTitle.Text = "История зарядок";
        }

        private void ShowEquipmentToChargeView()
        {
            CurrentView.Content = new EquipmentToChargeView(_dataService, _currentUser.Id);
            CurrentViewTitle.Text = "Требует зарядки";
        }

        private void ShowOverdueEquipmentView()
        {
            CurrentView.Content = new OverdueEquipmentView(_dataService);
            CurrentViewTitle.Text = "Просроченные";
        }

        private void ShowCategoriesView()
        {
            CurrentView.Content = new CategoriesView(_dataService);
            CurrentViewTitle.Text = "Категории оборудования";
        }

        private void ShowUsersView()
        {
            CurrentView.Content = new UsersView(_dataService);
            CurrentViewTitle.Text = "Пользователи системы";
        }

        private void ShowReportsView()
        {
            CurrentView.Content = new ReportsView(_dataService);
            CurrentViewTitle.Text = "Отчеты";
        }

        #endregion

        #region Button Click Handlers

        private void AddChargeButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddChargeWindow(_dataService, _currentUser.Id);
            if (window.ShowDialog() == true)
            {
                ShowChargeHistoryView();
            }
        }

        private void ShowChargeHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            ShowChargeHistoryView();
        }

        private void ShowEquipmentToChargeButton_Click(object sender, RoutedEventArgs e)
        {
            ShowEquipmentToChargeView();
        }

        private void ShowOverdueEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            ShowOverdueEquipmentView();
        }

        private void ShowCategoriesButton_Click(object sender, RoutedEventArgs e)
        {
            ShowCategoriesView();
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

        #endregion
    }
}