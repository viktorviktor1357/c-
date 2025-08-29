using System.Windows.Controls;

namespace Charging
{
    public partial class ReportsView : UserControl
    {
        private readonly DataService _dataService;

        public ReportsView(DataService dataService)
        {
            InitializeComponent();
            _dataService = dataService;
        }
    }
}