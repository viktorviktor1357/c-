
using Charging.ViewModels;
using System.Windows;

namespace Charging.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = App.ServiceProvider.GetService<LoginViewModel>();
        }
    }
}