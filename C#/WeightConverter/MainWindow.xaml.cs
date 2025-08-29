using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WeightConverter
{
    public partial class MainWindow : Window
    {
        private const double PoundsToGrams = 453.592;

        public MainWindow()
        {
            InitializeComponent();
            GenerateConversionTable();
        }

        private void GenerateConversionTable()
        {
            var data = new List<WeightConversion>();

            for (int pounds = 1; pounds <= 20; pounds++)
            {
                data.Add(new WeightConversion
                {
                    Pounds = pounds,
                    Kilograms = Math.Round(pounds * PoundsToGrams / 1000, 3),
                    Grams = Math.Round(pounds * PoundsToGrams, 1)
                });
            }

            conversionTable.ItemsSource = data;
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(inputPounds.Text, out double pounds) || pounds < 0.1 || pounds > 200)
            {
                MessageBox.Show("Пожалуйста, введите число от 0.1 до 200", "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double grams = pounds * PoundsToGrams;
            double kilograms = grams / 1000;

            resultText.Text = $"{pounds} фунтов = {Math.Round(kilograms, 3)} кг ({Math.Round(grams, 1)} г)";
        }
    }

    public class WeightConversion
    {
        public int Pounds { get; set; }
        public double Kilograms { get; set; }
        public double Grams { get; set; }
    }
}
