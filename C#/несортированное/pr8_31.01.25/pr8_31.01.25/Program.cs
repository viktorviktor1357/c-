using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr8_31._01._25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Привет, пользователь!");
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Выберите задачу");
                Console.WriteLine("1-задача про стол 492");
                Console.WriteLine("0 - выход");
                Console.Write("Ваш выбор:");
                string choice = Console.ReadLine();
                if (choice == "0") break;
                if(choice=="1")
                {
                    SolveDominoTask();
                }
                else
                {
                    Console.WriteLine("Некорректный ввод. Попробуйте снова.");
                }

                 }
        }
        static void SolveDominoTask()
        {
            Random size = new Random();
            int a = size.Next(25, 101);//длина
            int b = size.Next(25, 101);//ширина
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Размеры стола:{a}*{b} см");
            Console.ResetColor();
            int c, d, e;
            while (true)
            {
                Console.Write("введите размер c, он должен быть от 2 до 7:");
                c=Convert.Tolnt32(ConsoleWriteLine)



            }






        }
    }
}
