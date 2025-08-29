using System.Linq;
using System.Windows.Controls;

namespace Charging
{
    public partial class OverdueEquipmentView : UserControl
    {
        private readonly DataService _dataService;

        public OverdueEquipmentView(DataService dataService)
        {
            InitializeComponent();
            _dataService = dataService;
            LoadOverdueEquipment();
        }

        private void LoadOverdueEquipment()
        {
            var equipment = _dataService.GetOverdueEquipment();
            OverdueEquipmentDataGrid.ItemsSource = equipment;
        }
    }
}