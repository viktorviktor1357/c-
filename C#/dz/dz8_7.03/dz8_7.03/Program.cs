using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz8_7._03
{

    class Program
    {
        static void Main()
        {
            string[] footballTeams = {
            "Динамо", "Спартак", "Зенит", "ЦСКА", "Локомотив",
            "Краснодар", "Рубин", "Ростов", "Крылья", "Урал",
            "Арсенал", "Ахмат", "Уфа", "Сочи", "Химки"
        };

            string[] months = {
            "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
            "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
        };

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("====================================");
                Console.WriteLine("         ВЫБЕРИТЕ ЗАДАЧУ           ");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Задача №348 (Футбольные команды)");
                Console.WriteLine("2. Задача №332 (Журналы и газеты)");
                Console.WriteLine("3. Задача №333 (Осадки)");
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
                Console.WriteLine($"ЗАДАЧА №{348 + choice - 1}");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("====================================");

                switch (choice)
                {
                    case 1:
                        FootballTask(footballTeams);
                        break;
                    case 2:
                        MagazinesTask();
                        break;
                    case 3:
                        PrecipitationTask(months);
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

        static void FootballTask(string[] teams)
        {
            Console.WriteLine("Условие: Анализ футбольных команд");
            Console.Write("Введите количество команд (0-12): ");

            int teamCount;
            while (!int.TryParse(Console.ReadLine(), out teamCount) || teamCount < 0 || teamCount > 12)
            {
                Console.Write("Ошибка! Введите число от 0 до 12: ");
            }

            if (teamCount == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nНет команд для анализа");
                Console.ResetColor();
                return;
            }

            Random rnd = new Random();
            var selectedTeams = teams.OrderBy(x => rnd.Next()).Take(teamCount).ToArray();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nВыбранные команды:");
            Console.WriteLine(string.Join(", ", selectedTeams));
            Console.WriteLine("\nРезультаты матчей (3-победа, 1-ничья, 0-поражение):");

            int[,] results = new int[teamCount, 10];
            int[] totalPoints = new int[teamCount];
            int wins = 0, draws = 0, losses = 0;

            for (int i = 0; i < teamCount; i++)
            {
                Console.Write($"{selectedTeams[i],-10}: ");
                for (int j = 0; j < 10; j++)
                {
                    int result = rnd.Next(0, 3);
                    if (result == 2)
                    {
                        results[i, j] = 3;
                        wins++;
                    }
                    else if (result == 1)
                    {
                        results[i, j] = 1;
                        draws++;
                    }
                    else
                    {
                        results[i, j] = 0;
                        losses++;
                    }
                    totalPoints[i] += results[i, j];
                    Console.Write($"{results[i, j]} ");
                }
                Console.WriteLine($"| Всего: {totalPoints[i]} | Среднее: {totalPoints[i] / 10.0:F1}");
            }

            int maxPoints = totalPoints.Max();
            int minPoints = totalPoints.Min();
            var bestTeam = selectedTeams[Array.IndexOf(totalPoints, maxPoints)];
            var worstTeam = selectedTeams[Array.IndexOf(totalPoints, minPoints)];

            int[] winCounts = new int[teamCount];
            for (int i = 0; i < teamCount; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (results[i, j] == 3) winCounts[i]++;
                }
            }
            var mostWinsTeam = selectedTeams[Array.IndexOf(winCounts, winCounts.Max())];

            var allPoints = results.Cast<int>().Where(p => p > 0).ToArray();
            var mode = allPoints.GroupBy(p => p)
                               .OrderByDescending(g => g.Count())
                               .First()
                               .Key;

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nИТОГОВАЯ СТАТИСТИКА:");
            Console.WriteLine($"a) Побед: {wins}, Ничьих: {draws}, Поражений: {losses}");
            Console.WriteLine($"b) Лучшая команда: {bestTeam} ({maxPoints} очков)");
            Console.WriteLine($"   Худшая команда: {worstTeam} ({minPoints} очков)");
            Console.WriteLine($"c) Команда с наибольшим числом побед: {mostWinsTeam}");
            Console.WriteLine($"d) Мода очков: {mode}");
            Console.ResetColor();
        }

        static void MagazinesTask()
        {
            Console.WriteLine("Условие: Расчет газет и журналов");
            Console.Write("Введите количество страниц в журналах (13-42): ");

            int journalPages;
            while (!int.TryParse(Console.ReadLine(), out journalPages) || journalPages < 13 || journalPages > 42)
            {
                Console.Write("Ошибка! Введите число от 13 до 42: ");
            }

            Random rnd = new Random();
            int totalPages = rnd.Next(101, 349);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nОбщее количество страниц: {totalPages}");

            int maxJournals = 18;
            int newspapers = 0;
            int journals = 0;

            for (int j = 1; j <= maxJournals; j++)
            {
                int remainingPages = totalPages - j * journalPages;
                if (remainingPages >= 0)
                {
                    int minNewspapers = 2 * j;
                    int newspaperPages = rnd.Next(5, 13);
                    int possibleNewspapers = remainingPages / newspaperPages;

                    if (possibleNewspapers >= minNewspapers)
                    {
                        journals = j;
                        newspapers = possibleNewspapers;
                        break;
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nИТОГОВАЯ СТАТИСТИКА:");
            Console.WriteLine($"Журналов: {journals} (по {journalPages} страниц)");
            Console.WriteLine($"Газет: {newspapers} (по {(newspapers > 0 ? (totalPages - journals * journalPages) / newspapers : 0)} страниц)");
            Console.WriteLine($"Общее количество: {journals + newspapers} изданий");
            Console.ResetColor();
        }

        static void PrecipitationTask(string[] months)
        {
            Console.WriteLine("Условие: Анализ осадков");
            Console.Write("Введите количество осадков за месяц (100-999 мм): ");

            int totalPrecipitation;
            while (!int.TryParse(Console.ReadLine(), out totalPrecipitation) || totalPrecipitation < 100 || totalPrecipitation > 999)
            {
                Console.Write("Ошибка! Введите трехзначное число (100-999): ");
            }

            Random rnd = new Random();
            string month = months[rnd.Next(months.Length)];
            int daysInMonth = DateTime.DaysInMonth(DateTime.Now.Year, Array.IndexOf(months, month) + 1);

            int[] dailyPrecipitation = new int[daysInMonth];
            int remaining = totalPrecipitation;

            for (int i = 0; i < daysInMonth - 1; i++)
            {
                int max = (int)Math.Min(remaining * 0.5, 50);
                dailyPrecipitation[i] = rnd.Next(0, max + 1);
                remaining -= dailyPrecipitation[i];
            }
            dailyPrecipitation[daysInMonth - 1] = remaining;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nМесяц: {month}");
            Console.WriteLine("Осадки по дням:");

            for (int i = 0; i < daysInMonth; i++)
            {
                Console.Write($"{i + 1:D2}: {dailyPrecipitation[i]}мм | ");
                if ((i + 1) % 7 == 0) Console.WriteLine();
            }

            int maxDaily = dailyPrecipitation.Max();
            int minDaily = dailyPrecipitation.Min();
            var maxDays = Enumerable.Range(0, daysInMonth)
                                  .Where(i => dailyPrecipitation[i] == maxDaily)
                                  .Select(i => i + 1);
            var minDays = Enumerable.Range(0, daysInMonth)
                                  .Where(i => dailyPrecipitation[i] == minDaily)
                                  .Select(i => i + 1);

            int evenDaysSum = 0;
            for (int i = 1; i < daysInMonth; i += 2)
            {
                evenDaysSum += dailyPrecipitation[i];
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n\nИТОГОВАЯ СТАТИСТИКА:");
            Console.WriteLine($"Максимальные осадки: {maxDaily}мм в дни: {string.Join(", ", maxDays)}");
            Console.WriteLine($"Минимальные осадки: {minDaily}мм в дни: {string.Join(", ", minDays)}");
            Console.WriteLine($"Сумма осадков в четные дни: {evenDaysSum}мм");
            Console.WriteLine($"Общее количество осадков: {dailyPrecipitation.Sum()}мм");
            Console.ResetColor();
        }
    }
}
