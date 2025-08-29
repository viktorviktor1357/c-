using System.Windows;
using System.Windows.Input;

namespace social
{
    public partial class ExitWindow : Window
    {
        public ExitWindow()
        {
            InitializeComponent();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Logo_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }
    }
}
