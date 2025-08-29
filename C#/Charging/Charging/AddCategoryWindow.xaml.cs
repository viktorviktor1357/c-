using Charging.Model;
using System.Windows;

namespace Charging
{
    public partial class AddCategoryWindow : Window
    {
        private readonly DataService _dataService;

        public AddCategoryWindow(DataService dataService)
        {
            InitializeComponent();
            _dataService = dataService;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите название категории", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var category = new Category
            {
                Name = NameTextBox.Text
            };

            _dataService.AddCategory(category);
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