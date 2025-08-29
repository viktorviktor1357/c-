using System.Windows;

namespace TaskSolver
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Task1_Click(object sender, RoutedEventArgs e)
        {
            TemperatureConverterWindow task1Window = new TemperatureConverterWindow();
            task1Window.Show();
        }

        private void Task2_Click(object sender, RoutedEventArgs e)
        {
            ResistanceWindow task2Window = new ResistanceWindow();
            task2Window.Show();
        }

        private void Task3_Click(object sender, RoutedEventArgs e)
        {
            BankDepositWindow task3Window = new BankDepositWindow();
            task3Window.Show();
        }
    }
}