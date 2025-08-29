using System;
using System.Windows;
using System.Windows.Controls;

namespace TaskSolver
{
    public partial class TemperatureConverterWindow : Window
    {
        public TemperatureConverterWindow()
        {
            InitializeComponent();
        }

        private void ConvertButton_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(TemperatureTextBox.Text, out double temperature))
            {
                string inputType = ((ComboBoxItem)InputTypeComboBox.SelectedItem).Content.ToString();
                string outputType = ((ComboBoxItem)OutputTypeComboBox.SelectedItem).Content.ToString();

                double result = ConvertTemperature(temperature, inputType, outputType);
                ResultTextBlock.Text = $"Результат: {result} {outputType}";
            }
            else
            {
                ResultTextBlock.Text = "Ошибка ввода температуры.";
            }
        }

        private double ConvertTemperature(double temperature, string inputType, string outputType)
        {
            if (inputType == outputType)
                return temperature;

            double celsius;

            if (inputType == "Фаренгейт")
            {
                celsius = (temperature - 32) * 5 / 9;
            }
            else if (inputType == "Кельвин")
            {
                celsius = temperature - 273.15;
            }
            else
            {
                celsius = temperature;
            }

            if (outputType == "Фаренгейт")
            {
                return celsius * 9 / 5 + 32;
            }
            else if (outputType == "Кельвин")
            {
                return celsius + 273.15;
            }
            else
            {
                return celsius;
            }
        }
    }
}