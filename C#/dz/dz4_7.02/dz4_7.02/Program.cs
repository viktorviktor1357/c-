using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {

        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("====================================");
            Console.WriteLine("         МЕНЮ ВЫБОРА ЗАДАЧ         ");
            Console.WriteLine("1. Задача №583 (Сопротивления)");
            Console.WriteLine("2. Задача №584 (Плотность населения)");
            Console.WriteLine("0. Выход из программы");
            Console.WriteLine("====================================");
            Console.Write("Выберите задачу (0-2): ");

            int choice;
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 0 || choice > 2)
            {
                Console.Write("Некорректный ввод. Выберите 0, 1 или 2: ");
            }

            if (choice == 0) break;

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"ЗАДАЧА №{583 + choice - 1}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("====================================");

            switch (choice)
            {
                case 1:
                    Task583();
                    break;
                case 2:
                    Task584();
                    break;
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n====================================");
            Console.Write("1 - Вернуться в меню, 0 - Выход: ");
            int exitChoice;
            while (!int.TryParse(Console.ReadLine(), out exitChoice) || (exitChoice != 0 && exitChoice != 1))
            {
                Console.Write("Некорректный ввод. Введите 0 или 1: ");
            }
            if (exitChoice == 0) break;
        }
    }

    static void Task583()
    {
        Console.WriteLine("Условие: Расчет общего сопротивления параллельно соединенных резисторов");
        Console.Write("Введите количество резисторов (1-12): ");

        int count;
        while (!int.TryParse(Console.ReadLine(), out count) || count < 1 || count > 12)
        {
            Console.Write("Некорректный ввод. Введите число от 1 до 12: ");
        }

        Random rnd = new Random();
        double[] resistances = new double[count];
        double sumReciprocal = 0;

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\nСопротивления резисторов (Ом):");
        for (int i = 0; i < count; i++)
        {
            resistances[i] = Math.Round(rnd.Next(1, 131) * 0.5);
            sumReciprocal += 1 / resistances[i];
            Console.WriteLine($"Резистор {i + 1}: {resistances[i]} Ом");
        }

        double totalResistance = Math.Round(1 / sumReciprocal, 2);

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"\nИТОГ: Общее сопротивление цепи = {totalResistance} Ом");
    }

    static void Task584()
    {
        Console.WriteLine("Условие: Расчет плотности населения по районам");
        Console.Write("Введите количество районов (1-12): ");

        int count;
        while (!int.TryParse(Console.ReadLine(), out count) || count < 1 || count > 12)
        {
            Console.Write("Некорректный ввод. Введите число от 1 до 12: ");
        }

        Random rnd = new Random();
        int[] population = new int[count];
        int[] area = new int[count];
        double[] density = new double[count];

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\nДанные по районам:");
        Console.WriteLine("Район\tНаселение (тыс.)\tПлощадь (км²)\tПлотность (тыс./км²)");

        for (int i = 0; i < count; i++)
        {
            population[i] = rnd.Next(15, 1201);
            area[i] = rnd.Next(100, 2201);
            density[i] = Math.Round((double)population[i] / area[i], 4);
            Console.WriteLine($"{i + 1}\t{population[i]}\t\t\t{area[i]}\t\t{density[i]}");
        }

        double totalArea = area.Sum();
        double minDensity = density.Min();
        double maxDensity = density.Max();
        double avgDensity = density.Average();
        double diffMinMax = Math.Round(maxDensity - minDensity, 4);
        double diffMinAvg = Math.Round(avgDensity - minDensity, 4);

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"\nИТОГ:");
        Console.WriteLine($"Общая площадь территории: {totalArea} км²");
        Console.WriteLine($"Разница плотности (макс - мин): {diffMinMax} тыс./км²");
        Console.WriteLine($"Разница плотности (сред - мин): {diffMinAvg} тыс./км²");
    }
}