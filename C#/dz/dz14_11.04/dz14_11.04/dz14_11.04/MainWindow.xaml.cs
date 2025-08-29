using System;
using System.Windows;
using System.Windows.Controls;

namespace NumberAnalyzer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AnalyzeButton_Click(object sender, RoutedEventArgs e)
        {
            ResultsContainer.Children.Clear();

            if (!int.TryParse(NumberInput.Text, out int number))
            {
                StatusText.Text = "Ошибка: Введите целое число!";
                return;
            }

            if (number < 120 || number > 1500)
            {
                StatusText.Text = "Ошибка: Число должно быть от 120 до 1500!";
                return;
            }

            StatusText.Text = $"Анализ числа {number} выполнен успешно";

            // Получаем цифры числа
            var digits = GetDigits(number);

            // Добавляем результаты анализа
            AddResult($"а) Количество цифр: {digits.Length}");
            AddResult($"б) Сумма цифр: {SumDigits(digits)}");
            AddResult($"в) Произведение цифр: {MultiplyDigits(digits)}");
            AddResult($"г) Среднее арифметическое цифр: {AverageDigits(digits):F2}");
            AddResult($"д) Сумма квадратов цифр: {SumSquaredDigits(digits)}");
            AddResult($"е) Сумма кубов цифр: {SumCubedDigits(digits)}");
            AddResult($"ж) Первая цифра: {digits[0]}");
            AddResult($"з) Сумма первой и последней цифр: {digits[0] + digits[digits.Length - 1]}"); // Изменено здесь
        }

        private int[] GetDigits(int number)
        {
            string numStr = number.ToString();
            int[] digits = new int[numStr.Length];

            for (int i = 0; i < numStr.Length; i++)
            {
                digits[i] = int.Parse(numStr[i].ToString());
            }

            return digits;
        }

        private int SumDigits(int[] digits)
        {
            int sum = 0;
            foreach (var digit in digits)
            {
                sum += digit;
            }
            return sum;
        }

        private int MultiplyDigits(int[] digits)
        {
            int product = 1;
            foreach (var digit in digits)
            {
                product *= digit;
            }
            return product;
        }

        private double AverageDigits(int[] digits)
        {
            return (double)SumDigits(digits) / digits.Length;
        }

        private int SumSquaredDigits(int[] digits)
        {
            int sum = 0;
            foreach (var digit in digits)
            {
                sum += digit * digit;
            }
            return sum;
        }

        private int SumCubedDigits(int[] digits)
        {
            int sum = 0;
            foreach (var digit in digits)
            {
                sum += digit * digit * digit;
            }
            return sum;
        }

        private void AddResult(string text)
        {
            ResultsContainer.Children.Add(new TextBlock
            {
                Text = text,
                Margin = new Thickness(0, 0, 0, 5)
            });
        }
    }
}