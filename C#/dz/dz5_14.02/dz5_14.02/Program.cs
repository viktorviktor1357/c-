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
            Console.WriteLine("====================================");
            Console.WriteLine("1. Задача №556 (Автомобили)");
            Console.WriteLine("2. Задача №557 (Сопротивления)");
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
            Console.WriteLine($"ЗАДАЧА №{556 + choice - 1}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("====================================");

            switch (choice)
            {
                case 1:
                    Task556();
                    break;
                case 2:
                    Task557();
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

    static void Task556()
    {
        double[] distances = new double[3];
        for (int i = 0; i < 3; i++)
        {
            Console.Write($"Введите длину участка {i+1} (км): ");
            while (!double.TryParse(Console.ReadLine(), out distances[i]) || distances[i] <= 0)
            {
                Console.Write("Ошибка! Введите число > 0: ");
            }
        }

        Random rand = new Random();
        double maxSpeed = 0;
        int carNumber = 0;

        Console.WriteLine("\nВремя движения автомобилей:");
        for (int i = 0; i < 20; i++)
        {
            double time = Math.Round(rand.NextDouble() * 5 + 1, 2);
            Console.WriteLine($"Авто {i+1}: {time} ч");
            
            double speed = distances.Sum() / time;
            if (speed > maxSpeed)
            {
                maxSpeed = speed;
                carNumber = i + 1;
            }
        }

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"\nАвтомобиль с макс. скоростью: №{carNumber}");
        Console.WriteLine($"Скорость: {Math.Round(maxSpeed, 2)} км/ч");
        Console.ResetColor();
    }

    static void Task557()
    {
        Console.WriteLine("Условие: Найти сопротивления с минимальным током");

        Random rnd = new Random();
        double[] voltages = new double[20];
        double[] resistances = new double[20];
        double[] currents = new double[20];

        
        for (int i = 0; i < 20; i++)
        {
            voltages[i] = Math.Round(rnd.NextDouble() * 100 + 1, 2); 
            resistances[i] = Math.Round(rnd.NextDouble() * 100 + 0.1, 2); 
            currents[i] = Math.Round(voltages[i] / resistances[i], 4);
        }

   
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("\n№\tНапряжение (В)\tСопротивление (Ом)\tТок (А)");
        for (int i = 0; i < 20; i++)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"{i + 1}\t{voltages[i]}");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write($"\t\t{resistances[i]}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\t\t\t{currents[i]}");
        }

      
        var sortedCurrents = currents
            .Select((current, index) => new { Current = current, Index = index })
            .OrderBy(x => x.Current)
            .Take(3)
            .ToList();

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\nИТОГ: Три сопротивления с минимальным током:");
        foreach (var item in sortedCurrents)
        {
            Console.WriteLine($"№{item.Index + 1}: Ток = {item.Current} А " + $"(U={voltages[item.Index]} В, R={resistances[item.Index]} Ом)");
        }
    }
}