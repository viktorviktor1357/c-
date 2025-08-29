using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace PoundsToGramsConverter
{
    public partial class MainWindow : Window
    {
        private const double PoundsToGrams = 453.592; // 1 фунт = 453.592 грамма

        public MainWindow()
        {
            InitializeComponent();
            InitializeConversionTable();
        }

        private void InitializeConversionTable()
        {
            var conversionData = new List<ConversionItem>();

            for (int pounds = 1; pounds <= 20; pounds++)
            {
                double kilograms = pounds * PoundsToGrams / 1000;
                conversionData.Add(new ConversionItem
                {
                    Pounds = pounds,
                    Kilograms = kilograms
                });
            }

            ConversionTable.ItemsSource = conversionData;
        }

        private void ConvertButton_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(PoundsInput.Text, out double pounds) || pounds < 0.1 || pounds > 200)
            {
                StatusText.Text = "Ошибка: введите число от 0.1 до 200";
                ResultText.Text = "";
                return;
            }

            double grams = pounds * PoundsToGrams;
            ResultText.Text = $"{pounds} фунтов = {grams:F2} граммов\n" +
                              $"({grams / 1000:F3} килограммов)";

            StatusText.Text = "Конвертация выполнена успешно";
        }
    }

    public class ConversionItem
    {
        public int Pounds { get; set; }
        public double Kilograms { get; set; }
    }
}