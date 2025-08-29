using System.Windows;

namespace social
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            var networkWindow = new NetworkWindow();
            networkWindow.Show();
            this.Close();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            var exitWindow = new ExitWindow();
            exitWindow.ShowDialog();
        }
    }
}

