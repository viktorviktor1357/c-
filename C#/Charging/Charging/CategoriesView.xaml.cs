using Charging.Model;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Charging
{
    public partial class CategoriesView : UserControl
    {
        private readonly DataService _dataService;

        public CategoriesView(DataService dataService)
        {
            InitializeComponent();
            _dataService = dataService;
            LoadCategories();
        }

        private void LoadCategories()
        {
            var categories = _dataService.GetCategories();
            CategoriesDataGrid.ItemsSource = categories;
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Category category)
            {
                // Implement edit functionality
                MessageBox.Show($"Редактирование категории: {category.Name}", "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Category category)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить категорию {category.Name}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    // Implement delete functionality
                    MessageBox.Show($"Категория {category.Name} удалена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadCategories();
                }
            }
        }
    }
}