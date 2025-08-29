using System.Linq;
using System.Windows.Controls;

namespace Charging
{
    public partial class EquipmentToChargeView : UserControl
    {
        private readonly DataService _dataService;
        private readonly int _userId;

        public EquipmentToChargeView(DataService dataService, int userId)
        {
            InitializeComponent();
            _dataService = dataService;
            _userId = userId;
            LoadEquipmentToCharge();
        }

        private void LoadEquipmentToCharge()
        {
            var equipment = _dataService.GetEquipmentNeedingCharge();
            EquipmentToChargeDataGrid.ItemsSource = equipment;
        }
    }
}