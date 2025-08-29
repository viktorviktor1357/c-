using Charging.Model;
using System.Linq;
using System.Windows;

namespace Charging
{
    public partial class AddChargeWindow : Window
    {
        private readonly DataService _dataService;
        private readonly int _userId;

        public AddChargeWindow(DataService dataService, int userId)
        {
            InitializeComponent();
            _dataService = dataService;
            _userId = userId;
            LoadEquipment();
        }

        private void LoadEquipment()
        {
            EquipmentComboBox.ItemsSource = _dataService.GetEquipment();
            EquipmentComboBox.DisplayMemberPath = "Name";
            EquipmentComboBox.SelectedValuePath = "Id";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (EquipmentComboBox.SelectedItem == null || ModeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите оборудование и режим", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var record = new ChargeRecord
            {
                EquipmentId = (int)EquipmentComboBox.SelectedValue,
                Mode = ModeComboBox.SelectedItem.ToString(),
                UserId = _userId
            };

            _dataService.AddChargeRecord(record);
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