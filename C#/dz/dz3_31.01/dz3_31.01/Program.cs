using System;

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
            Console.WriteLine("1. Задача с конвертом и открыткой");
            Console.WriteLine("2. Задача с поиском элемента в массиве");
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
            Console.WriteLine($"ЗАДАЧА №{choice}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("====================================");

            switch (choice)
            {
                case 1:
                    Task1();
                    break;
                case 2:
                    Task2();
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

    static void Task1()
    {
        Console.WriteLine("Условие: Определить, войдет ли открытка в конверт с учетом зазора 1 мм с каждой стороны");
        Console.WriteLine("Размеры конверта генерируются автоматически...");

        Random rnd = new Random();
        double a = Math.Round(rnd.Next(10, 73) * 0.5, 1);
        double b = Math.Round(rnd.Next(10, 73) * 0.5, 1);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\nСгенерированные размеры конверта: {a} мм × {b} мм");

        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("\nВведите ширину открытки (c) в мм: ");
        double c;
        while (!double.TryParse(Console.ReadLine(), out c) || c <= 0)
        {
            Console.Write("Некорректный ввод. Введите положительное число: ");
        }

        Console.Write("Введите высоту открытки (d) в мм: ");
        double d;
        while (!double.TryParse(Console.ReadLine(), out d) || d <= 0)
        {
            Console.Write("Некорректный ввод. Введите положительное число: ");
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\nРазмеры открытки: {c} мм × {d} мм");
        Console.WriteLine($"Требуемый зазор: 1 мм с каждой стороны (итого +2 мм к размерам)");

        bool fitsNormal = (a >= c + 2) && (b >= d + 2);
        bool fitsRotated = (a >= d + 2) && (b >= c + 2);
        bool fits = fitsNormal || fitsRotated;

        Console.ForegroundColor = fits ? ConsoleColor.Blue : ConsoleColor.Red;
        if (fits)
        {
            if (fitsNormal && fitsRotated)
                Console.WriteLine("\nИТОГ: Открытка помещается в конверт в любом положении!");
            else if (fitsNormal)
                Console.WriteLine("\nИТОГ: Открытка помещается в конверт в обычном положении");
            else
                Console.WriteLine("\nИТОГ: Открытка помещается в конверт при повороте на 90°");
        }
        else
        {
            Console.WriteLine("\nИТОГ: Открытка НЕ помещается в конверт ни в одном положении");
        }
    }

    static void Task2()
    {
        Console.WriteLine("Условие: Проверить наличие элемента со значением 4 в массиве [1, 2, 5, 9, 4, 13, 4, 10]");

        int[] array = { 1, 2, 5, 9, 4, 13, 4, 10 };

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\nМассив для проверки:");
        Console.WriteLine(string.Join(", ", array));

        bool found = false;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == 4)
            {
                found = true;
                break;
            }
        }

        Console.ForegroundColor = found ? ConsoleColor.Blue : ConsoleColor.Red;
        Console.WriteLine("\nИТОГ: " + (found ? "Есть!" : "Не найдено"));
    }
}