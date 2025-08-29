using System;
using System.Windows;

namespace TaskSolver
{
    public partial class BankDepositWindow : Window
    {
        public BankDepositWindow()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(DepositTextBox.Text, out double deposit))
            {
                double interestRate;

                if (deposit < 1000)
                {
                    interestRate = 0.05;
                }
                else if (deposit >= 1000 && deposit <= 3000)
                {
                    interestRate = 0.07;
                }
                else // deposit > 3000
                {
                    interestRate = 0.10;
                }

                double totalAmount = deposit * (1 + interestRate);
                ResultTextBlock.Text = $"Общая сумма с процентами: {totalAmount:F2}";
            }
            else
            {
                ResultTextBlock.Text = "Ошибка ввода суммы вклада.";
            }
        }
    }
}