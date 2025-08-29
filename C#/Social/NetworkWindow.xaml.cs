using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace social
{
    public partial class NetworkWindow : Window
    {
        private string selectedNetwork = "";
        private Random random = new Random();

        public NetworkWindow()
        {
            InitializeComponent();
        }

        private void SocialNetwork_Checked(object sender, RoutedEventArgs e)
        {
            var radioButton = sender as RadioButton;
            selectedNetwork = radioButton.Tag.ToString();


            networkLogo.Source = new BitmapImage(new Uri($"images/{selectedNetwork}.png", UriKind.Relative));
            statsPanel.Visibility = Visibility.Collapsed;
        }

        private void GetInfo_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(selectedNetwork))
            {
                MessageBox.Show("Выберите социальную сеть", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            int womenPercent = random.Next(10, 96);
            int menPercent = 100 - womenPercent;
            genderStats.Text = $"Женщины - {womenPercent}% Мужчины - {menPercent}%";



            int[] agePercents = new int[6];
            int remaining = 100;

            for (int i = 0; i < agePercents.Length - 1; i++)
            {
                int max = remaining - (10 * (agePercents.Length - i - 1));
                agePercents[i] = random.Next(10, Math.Max(11, max));
                remaining -= agePercents[i];
            }

            agePercents[agePercents.Length - 1] = remaining;

            Debug.Assert(agePercents.Sum() == 100);

            ageStats.Text = $"До 18 лет - {agePercents[0]}%\n" +
                           $"18-24 лет - {agePercents[1]}%\n" +
                           $"25-34 лет - {agePercents[2]}%\n" +
                           $"35-44 лет - {agePercents[3]}%\n" +
                           $"45-54 лет - {agePercents[4]}%\n" +
                           $"55 лет и старше - {agePercents[5]}%";


            string[] allFeatures = {
                "Создание профиля с данными о себе (имя и фамилия, дата рождения, образование, место работы и пр.)",
                "Приватное (через личные сообщения) и публичное (через записи на «стене») общение с другими пользователями.",
                "Обмен медиафайлами, голосовыми сообщениями, использование стикеров",
                "Размещение контента (статьи, фотографии, аудиозаписи видеоролики и пр.)",
                "Создание групп и сообществ по интересам",
                "Проведение опросов и голосований",
                "Трансляции и видеозвонки",
                "Игры и развлекательные приложения"
            };


            Shuffle(allFeatures);
            features1.Text = $"1. {allFeatures[0]}";
            features2.Text = $"2. {allFeatures[1]}";
            features3.Text = $"3. {allFeatures[2]}";
            features4.Text = $"4. {allFeatures[3]}";

            statsPanel.Visibility = Visibility.Visible;
        }

        private void Shuffle(string[] array)
        {
            int n = array.Length;
            while (n > 1)
            {
                n--;
                int k = random.Next(n + 1);
                string value = array[k];
                array[k] = array[n];
                array[n] = value;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (statsPanel.Visibility != Visibility.Visible)
            {
                MessageBox.Show("Сначала получите статистику", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (saveFileDialog.ShowDialog() == true)
            {
                string content = $"Статистика по {selectedNetwork}:\n\n" +
                               $"Пол пользователей:\n{genderStats.Text}\n\n" +
                               $"Возраст пользователей:\n{ageStats.Text}\n\n" +
                               $"Возможности:\n{features1.Text}\n{features2.Text}\n{features3.Text}\n{features4.Text}";

                System.IO.File.WriteAllText(saveFileDialog.FileName, content);
                MessageBox.Show("Данные успешно сохранены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void Logo_MouseDown(object sender, MouseButtonEventArgs e)
        {
            BackButton_Click(sender, e);
        }
    }
}
