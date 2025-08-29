using System;
using System.Windows;

namespace TaskSolver
{
    public partial class ResistanceWindow : Window
    {
        public ResistanceWindow()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(Resistance1TextBox.Text, out double r1) &&
                double.TryParse(Resistance2TextBox.Text, out double r2) &&
                double.TryParse(Resistance3TextBox.Text, out double r3))
            {
                double parallelResistance = 1 / (1 / r1 + 1 / r2 + 1 / r3);
                double seriesResistance = r1 + r2 + r3;

                ResultTextBlock.Text = $"Параллельное соединение: {parallelResistance:F2} Ом\nПоследовательное соединение: {seriesResistance:F2} Ом";
            }
            else
            {
                ResultTextBlock.Text = "Ошибка ввода сопротивлений.";
            }
        }
    }
}