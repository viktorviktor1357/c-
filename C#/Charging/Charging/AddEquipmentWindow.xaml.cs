using Charging.Model;
using System;
using System.Linq;
using System.Windows;

namespace Charging
{
    public partial class AddEquipmentWindow : Window
    {
        private readonly DataService _dataService;

        public AddEquipmentWindow(DataService dataService)
        {
            InitializeComponent();
            _dataService = dataService;
            LoadCategories();
        }

        private void LoadCategories()
        {
            CategoryComboBox.ItemsSource = _dataService.GetCategories();
            CategoryComboBox.DisplayMemberPath = "Name";
            CategoryComboBox.SelectedValuePath = "Id";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (CategoryComboBox.SelectedItem == null ||
                string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                !double.TryParse(ActiveModeTextBox.Text, out double activeHours) ||
                !double.TryParse(PassiveModeTextBox.Text, out double passiveHours))
            {
                MessageBox.Show("Пожалуйста, заполните все поля корректно", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var equipment = new Equipment
            {
                CategoryId = (int)CategoryComboBox.SelectedValue,
                Name = NameTextBox.Text,
                ActiveModeHours = activeHours,
                PassiveModeHours = passiveHours,
                LastCharged = DateTime.Now
            };

            _dataService.AddEquipment(equipment);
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