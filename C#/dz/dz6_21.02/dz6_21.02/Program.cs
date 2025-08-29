using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz6_21._02
{
    class Program
    {
        static void Main()
        {
            string[] surnames = {
            "Иванов", "Петров", "Сидоров", "Козлов", "Смирнов",
    "Попов", "Новиков", "Орлов", "Лебедев", "Егоров",
    "Павлов", "Зайцев", "Яковлев", "Медов", "Титов",
    "Гусев", "Быков", "Львов", "Шилов", "Котов",
    "Жуков", "Сафов", "Чернов", "Белов", "Кравц",
    "Дубов", "Щукин", "Фомин", "Юдин", "Ларин"
        };

            string[] subjects = { "Математика", "Физика", "Химия", "История", "Литература" };

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("ЗАДАЧА №543");
                Console.WriteLine("====================================");
                Console.WriteLine("Условие: Генерация оценок для учеников");
                Console.WriteLine("1. Вводится количество учеников (1-25)");
                Console.WriteLine("2. Система выбирает случайные фамилии");
                Console.WriteLine("3. Выбирается случайный предмет");
                Console.WriteLine("4. Генерируются оценки (2-5)");
                Console.WriteLine("5. Выводится таблица с результатами");
                Console.WriteLine("====================================\n");

                Console.Write("Введите количество учеников (1-25): ");
                int studentCount;
                while (!int.TryParse(Console.ReadLine(), out studentCount) || studentCount < 1 || studentCount > 25)
                {
                    Console.Write("Ошибка! Введите число от 1 до 25: ");
                }

                Random rnd = new Random();
                var selectedSurnames = surnames.OrderBy(x => rnd.Next()).Take(studentCount).ToArray();
                string subject = subjects[rnd.Next(subjects.Length)];

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\nВыбран предмет: {subject}");
                Console.WriteLine($"Ученики: {string.Join(", ", selectedSurnames)}\n");

                int[,] grades = new int[studentCount, 7];
                double[] averages = new double[studentCount];
                int[] gradeCounts = new int[4]; 

                Console.WriteLine("Оценки учеников:");
                Console.WriteLine("Фамилия\t\tОценки\t\tСредний балл");
                Console.WriteLine("------------------------------------");

                for (int i = 0; i < studentCount; i++)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"{selectedSurnames[i]}\t\t");

                    int sum = 0;
                    for (int j = 0; j < 7; j++)
                    {
                        grades[i, j] = rnd.Next(2, 6);
                        sum += grades[i, j];
                        gradeCounts[grades[i, j] - 2]++;
                        Console.Write($"{grades[i, j]} ");
                    }

                    averages[i] = Math.Round((double)sum / 7, 2);
                    Console.Write($"\t{averages[i]}");
                    Console.WriteLine();
                }

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("\nИТОГОВАЯ СТАТИСТИКА:");
                Console.WriteLine($"Пятерок: {gradeCounts[3]}");
                Console.WriteLine($"Четверок: {gradeCounts[2]}");
                Console.WriteLine($"Троек: {gradeCounts[1]}");
                Console.WriteLine($"Двоек: {gradeCounts[0]}");
                Console.ResetColor();

                Console.Write("\nПовторить? (1 - да, 0 - нет): ");
                int repeat;
                while (!int.TryParse(Console.ReadLine(), out repeat) || (repeat != 0 && repeat != 1))
                {
                    Console.Write("Ошибка! Введите 0 или 1: ");
                }

                if (repeat == 0) break;
            } while (true);
        }
    }
}
