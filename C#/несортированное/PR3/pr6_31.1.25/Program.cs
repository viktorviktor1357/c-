using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr6_31._1._25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Выберите задачу из списка ниже: ");
                Console.WriteLine("Задача 454\nЗадача 458\nЗадача 462\nЗадача 463\nЗадача 466\n");

                string numbet = Console.ReadLine();

                switch (numbet)
                {
                    case "454":
                        Task1();
                        break;
                    case "458":
                        Task2();
                        break;
                    case "462":
                        Task3();
                        break;
                    case "463":
                        Task4();
                        break;
                    case "466":
                        Task5();
                        break;
                    default:
                        Console.WriteLine("Неправильный выбор. Попробуйте еще раз.");
                        break;
                }
                //  Console.Clear();
                Console.WriteLine("Хотите продолжить? (да/нет)");
                string answer = Console.ReadLine().ToLower();
                if (answer != "да")
                {
                    Console.WriteLine("Досвидания!");
                    break;
                }
            }
        }
        static Random rnd = new Random();
        static bool TryReadInput<T>(out T value, string message) where T : struct
        {
            Console.WriteLine(message);
            string input = Console.ReadLine();

            if (typeof(T) == typeof(int) && int.TryParse(input, out var intValue))
            {
                value = (T)(object)intValue;
                return true;
            }

            if (typeof(T) == typeof(double) && double.TryParse(input, out var doubleValue))
            {
                value = (T)(object)doubleValue;
                return true;
            }

            Console.WriteLine("Ошибка ввода. Попробуйте снова.");
            value = default;
            return false;
        }

        static void Task1()
        {
            int trandomv = rnd.Next((int)0.7, 1200);
            Console.WriteLine($"Ваш объём тела равен: {trandomv}");

            if (TryReadInput(out int a, "Введите массу тела:"))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Ваша плотность материала равна: {a * trandomv}");
                Console.ResetColor();
            }
        }

        static void Task2()
        {   
            if (TryReadInput(out int number1, "Введите Число а:") &&
                TryReadInput(out int number2, "Введите Число b:"))
            {
                int random1= rnd.Next(1, 100);
                int random2 = rnd.Next(1, 100);

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Сумма чисел1: {number1 + random1}\nРазность чисел1: {number1 - random1}\nПроизведение чисел1: {number1 * random1}\nЧастное чисел1: {number1 / random1}");
                Console.WriteLine();
                Console.WriteLine($"Сумма чисел2: {number2 + random2}\nРазность чисел2: {number2 - random2}\nПроизведение чисел2: {number2 * random2}\nЧастное чисел2: {number2 / random2}");
                Console.ResetColor();
            }
        }

        static void Task3()
        {
            int monit = rnd.Next(1000, 99999);
            int block = rnd.Next(1000, 99999);
            int mouse = rnd.Next(100, 999);
            int keyboard = rnd.Next(100, 999);

            Console.WriteLine($"Стоимость Монитора {monit}\nСтоимость системного блока: {block}\nСтоимость Мышки: {mouse}\nСтоимость клавиатуры: {keyboard}");
            Console.WriteLine();
            int pc = monit + block + mouse + keyboard;
            Console.WriteLine($"3 Компьютера будут стоить: {pc * 3}");

            if (TryReadInput(out int n, "Введите Количество компьютеров:"))
            {
                Console.WriteLine($"{n} Копьютеров будут стоять: {n * pc}");
                Console.WriteLine();

                Console.WriteLine("Хотите повторить и вернуться к началу? (да/нет)");
                string answer = Console.ReadLine().ToLower();
                if (answer != "нет")
                {
                    Console.Clear();
                    Task3();
                }
            }
        }

        static void Task4()
        {
            if (TryReadInput(out int v1, "Введите скорость первого авто:") &&
                TryReadInput(out int v2, "Введите скорость второго авто:"))
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                int space = rnd.Next(100, 1000);
                int v = v1 + v2;

                Console.WriteLine($"Рандомное расстояние равно: {space}\nСумма скоростей равна: {v}\nАвтомобили встетятся через {space / v} Часов");
                Console.WriteLine();
                Console.ResetColor();

                Console.WriteLine("Хотите повторить и вернуться к началу? (да/нет)");
                string answer = Console.ReadLine().ToLower();
                if (answer != "нет")
                {
                    Console.Clear();
                    Task4();
                }
            }
        }
        static void PrintCentered(string text)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            int windowWidth = Console.WindowWidth;
            int textLength = text.Length;
            int spaces = (windowWidth - textLength) / 2;

            Console.WriteLine(new string(' ', spaces) + text);
        }

        static void Task5()
        {
            if (TryReadInput(out int edge, "Введите Длину стороны квадрата: от 12 до 120 мм"))
            {   
                if (edge < 12 || edge > 120)
                {
                    Console.WriteLine("Неправильный ввод. Попробуйте снова.");
                    return;
                }
                
                const int S1 = 543 * 130;
                int S2 = edge * edge;
                int number = S1 / S2;
                PrintCentered($"Площадь первого прямоугольника равна: {S1}");
                PrintCentered($"Площадь квадрата равна: {S2}");
                PrintCentered($"В прямоугольник помещается {number} квадратов");
                Console.ResetColor();

            }
        }
    }
}
