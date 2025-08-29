using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr11_21._02._2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Практическая работа№11");
                Console.WriteLine("Выберите задачу: (479, 480, 483, 487, 491, 548) или 0 для выхода:");

                int task = int.Parse(Console.ReadLine());
                if (task == 0) break;
                Console.Clear();
                switch (task)
                { 
                    case 480:
                        Task480();
                        break;
                    case 491:
                        Task491();
                        break;                
                    default:
                        Console.WriteLine("Некорректный номер задачи:");
                        break;
                }
                Console.WriteLine("\nХотите выполнить другую задачу?(да/нет)");
                string answer =
                Console.ReadLine().ToLower();
                if (answer != "да") break;
            }
        }
        
        static void Task480()
        {
            Console.WriteLine("Задача 480\n");
            Console.WriteLine("Введите расстояние в метрах (от 12 до 5000000):");
            double meters = double.Parse(Console.ReadLine());
            Console.WriteLine("Британская мера-Лига:" + meters / 4828);
            Console.WriteLine("Британская мера-Миля:" + meters / 1609);
            Console.WriteLine("Британская мера-Ярд:" + meters / 0.914);
            Console.WriteLine("Британская мера-Фут:" + meters / 0.305);
            Console.WriteLine("Американская мера-Дюйм:" + meters / 0.0254);
            Console.WriteLine("Старорусская мера-Пядь:" + meters / 0.1178);
            Console.WriteLine("Старорусская мера-Локоть:" + meters / 0.435);
            Console.WriteLine("Старорусская мера-Аршин:" + meters / 0.7112);
        }

        static void Task491()
        {
            Console.WriteLine("Задача 491\n");
            Console.WriteLine("Введите год:");
            int year = int.Parse(Console.ReadLine());
            bool leap = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
            Console.ForegroundColor = leap ?
                ConsoleColor.Blue : ConsoleColor.Red;
            Console.WriteLine(leap ? "Год високозный" : "Год не високозный");
            Console.ResetColor();
            Console.ReadKey();
        }

     

    }
}

