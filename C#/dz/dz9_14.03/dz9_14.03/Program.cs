using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz9_14._03
{
    class Program
    {
        static void Main()
        {
            string[] skiNames = {
            "Бьорген", "Устюгов", "Клебо", "Болсун", "Йоханссон",
            "Пилле", "Крюгер", "Сундбю", "Харви", "Маннинен",
            "Андерсен", "Полторанен", "Непряева", "Седова", "Сталь",
            "Ларсен", "Ортер", "Фосс", "Риш", "Колонья",
            "Хейккинен", "Бауэр", "Пяякконен", "Хага", "Иверсен",
            "Кук", "Белов", "Червоткин", "Мельников", "Спицов",
            "Тамми", "Аалто", "Лиив", "Кярп", "Зайцев"
        };

            string[] footballTeams = {
            "Зенит", "Спартак", "Локомотив", "Динамо", "Краснодар",
            "ЦСКА", "Ростов", "Рубин", "Ахмат", "Урал",
            "Сочи", "Химки", "Уфа", "Арсенал", "Оренбург",
            "Крылья", "Нижний", "Тамбов", "Ротор", "Енисей",
            "Тосно", "Анжи", "Амкар", "Мордовия", "Томь",
            "Волга", "Шинник", "Луч", "Балтика", "Факел",
            "Сокол", "КАМАЗ", "Спартак-2", "Зенит-2", "Чертаново",
            "Краснодар-2", "Динамо-2", "Рубин-2"
        };

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("====================================");
                Console.WriteLine("         ВЫБЕРИТЕ ЗАДАЧУ           ");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Задача №359 (Лыжные гонки)");
                Console.WriteLine("2. Задача №360 (Футбольные команды)");
                Console.WriteLine("3. Задача №361 (Осадки по месяцам)");
                Console.WriteLine("0. Выход");
                Console.WriteLine("====================================");
                Console.Write("Ваш выбор: ");

                int choice;
                while (!int.TryParse(Console.ReadLine(), out choice) || choice < 0 || choice > 3)
                {
                    Console.Write("Ошибка! Введите 0, 1, 2 или 3: ");
                }

                if (choice == 0) break;

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"ЗАДАЧА №{359 + choice - 1}");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("====================================");

                switch (choice)
                {
                    case 1:
                        SkiCompetitionTask(skiNames);
                        break;
                    case 2:
                        FootballTeamsTask(footballTeams);
                        break;
                    case 3:
                        PrecipitationByMonthTask();
                        break;
                }

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\n====================================");
                Console.Write("1 - Меню, 0 - Выход: ");
                int exitChoice;
                while (!int.TryParse(Console.ReadLine(), out exitChoice) || (exitChoice != 0 && exitChoice != 1))
                {
                    Console.Write("Ошибка! Введите 0 или 1: ");
                }
                if (exitChoice == 0) break;
            }
        }

        static void SkiCompetitionTask(string[] names)
        {
            Console.WriteLine("Условие: Анализ лыжных гонок");
            Console.Write("Введите количество участников (4-34): ");

            int participants;
            while (!int.TryParse(Console.ReadLine(), out participants) || participants < 4 || participants > 34)
            {
                Console.Write("Ошибка! Введите число от 4 до 34: ");
            }

            Random rnd = new Random();
            var selectedSkiers = names.OrderBy(x => rnd.Next()).Take(participants).ToArray();
            double[] results = new double[participants];

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nРезультаты гонки:");
            for (int i = 0; i < participants; i++)
            {
                results[i] = Math.Round(12 + rnd.NextDouble() * 10, 2); // 12.00 - 22.00
                Console.WriteLine($"{i + 1}. {selectedSkiers[i]} - {results[i]:0.00} мин");
            }

            double bestResult = results.Min();
            int bestSkierIndex = Array.IndexOf(results, bestResult);

            Console.ForegroundColor = ConsoleColor.Blue;
            
            Console.WriteLine($"\nЛучший результат: {bestResult:0.00} мин");
            Console.WriteLine($"Показал лыжник: {selectedSkiers[bestSkierIndex]}");
            Console.WriteLine($"Стартовый номер: {bestSkierIndex + 1}");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nИтоговые места:");
            var sortedResults = results.Select((r, i) => new { Time = r, Index = i })
                                     .OrderBy(x => x.Time)
                                     .ToList();

            for (int i = 0; i < sortedResults.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {selectedSkiers[sortedResults[i].Index]} - {sortedResults[i].Time:0.00} мин");
            }
            Console.ResetColor();
        }

        static void FootballTeamsTask(string[] teams)
        {
            Console.WriteLine("Условие: Анализ футбольных команд РПЛ");
            Console.Write("Введите количество команд (1-12): ");

            int teamCount;
            while (!int.TryParse(Console.ReadLine(), out teamCount) || teamCount < 1 || teamCount > 12)
            {
                Console.Write("Ошибка! Введите число от 1 до 12: ");
            }

            Random rnd = new Random();
            var selectedTeams = teams.OrderBy(x => rnd.Next()).Take(teamCount).ToArray();
            int[] points = new int[teamCount];

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nРезультаты команд:");
            for (int i = 0; i < teamCount; i++)
            {
                points[i] = rnd.Next(0, 100);
                Console.WriteLine($"{i + 1}. {selectedTeams[i]} - {points[i]} очков");
            }

            int minPoints = points.Min();
            int worstTeamIndex = Array.IndexOf(points, minPoints);

            Console.ForegroundColor = ConsoleColor.Blue;
           
            Console.WriteLine($"\nХудшая команда: {selectedTeams[worstTeamIndex]}");
            Console.WriteLine($"Количество очков: {minPoints}");
            Console.WriteLine($"Номер команды: {worstTeamIndex + 1}");
            Console.ResetColor();
        }

        static void PrecipitationByMonthTask()
        {
            string[] months = {
            "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
            "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
        };

            Console.WriteLine("Условие: Анализ осадков по месяцам");
            Console.Write("Введите номер месяца (1-12): ");

            int monthNumber;
            while (!int.TryParse(Console.ReadLine(), out monthNumber) || monthNumber < 1 || monthNumber > 12)
            {
                Console.Write("Ошибка! Введите число от 1 до 12: ");
            }

            string monthName = months[monthNumber - 1];
            int daysInMonth = DateTime.DaysInMonth(DateTime.Now.Year, monthNumber);

            Console.ForegroundColor = ConsoleColor.Yellow;
            if (monthNumber == 12 || monthNumber <= 2)
            {
                Console.WriteLine($"\n{monthName} - осадки будут в виде снега");
            }
            else
            {
                Console.WriteLine($"\n{monthName} - осадки в виде дождя");
            }

            Random rnd = new Random();
            int[] precipitation = new int[daysInMonth];
            int totalPrecipitation = rnd.Next(20, 200);

            for (int i = 0; i < daysInMonth; i++)
            {
                precipitation[i] = rnd.Next(0, 20);
            }

            double factor = (double)totalPrecipitation / precipitation.Sum();
            for (int i = 0; i < daysInMonth; i++)
            {
                precipitation[i] = (int)Math.Round(precipitation[i] * factor);
            }

            Console.WriteLine("\nОсадки по дням:");
            for (int i = 0; i < daysInMonth; i++)
            {
                Console.WriteLine($"{i + 1}. {precipitation[i]} мм");
            }

            int maxPrecipitation = precipitation.Max();
            int lastMaxDay = Array.LastIndexOf(precipitation, maxPrecipitation) + 1;

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\nМаксимальные осадки: {maxPrecipitation} мм");
            Console.WriteLine($"Дата последнего максимума: {lastMaxDay} {monthName}");
            Console.ResetColor();
        }
    }
}
