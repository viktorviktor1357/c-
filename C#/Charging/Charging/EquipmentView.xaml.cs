using Charging.Model;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Charging
{
    public partial class EquipmentView : UserControl
    {
        private readonly DataService _dataService;

        public EquipmentView(DataService dataService)
        {
            InitializeComponent();
            _dataService = dataService;
            LoadEquipment();
        }

        private void LoadEquipment()
        {
            var equipmentList = _dataService.GetEquipment();
            EquipmentDataGrid.ItemsSource = equipmentList;
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Equipment equipment)
            {
                // Implement edit functionality
                MessageBox.Show($"Редактирование оборудования: {equipment.Name}", "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Equipment equipment)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить {equipment.Name}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    // Implement delete functionality
                    MessageBox.Show($"Оборудование {equipment.Name} удалено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadEquipment();
                }
            }
        }
    }
}