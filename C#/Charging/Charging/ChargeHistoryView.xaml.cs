using System.Linq;
using System.Windows.Controls;

namespace Charging
{
    public partial class ChargeHistoryView : UserControl
    {
        private readonly DataService _dataService;
        private readonly int _userId;

        public ChargeHistoryView(DataService dataService, int userId)
        {
            InitializeComponent();
            _dataService = dataService;
            _userId = userId;
            LoadChargeHistory();
        }

        private void LoadChargeHistory()
        {
            var history = _dataService.GetChargeRecordsByUser(_userId);
            ChargeHistoryDataGrid.ItemsSource = history;
        }
    }
}