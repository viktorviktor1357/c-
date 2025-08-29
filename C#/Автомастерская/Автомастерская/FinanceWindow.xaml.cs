using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Автомастерская
{
    /// <summary>
    /// Логика взаимодействия для FinanceWindow.xaml
    /// </summary>
    public partial class FinanceWindow : Window
    {
        public FinanceWindow()
        {
            InitializeComponent();
        }

        private void InvoicesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
