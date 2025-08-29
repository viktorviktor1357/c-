using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr11_цымбалов
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите свой год рождения: ");
            int year = int.Parse(Console.ReadLine()); 
            Console.Write("Введите свой месяц рождения: ");
            int month = int.Parse(Console.ReadLine());
            Console.Write("Введите свой день рождения: ");
            int day= int.Parse(Console.ReadLine());
            while(year < 1900 || year > 2025 || month < 0 || month > 13 || day < 0 || day > 32)
            {
                if (year < 1900 || year > 2025)
                {
                    Console.Write("Введите свой год рождения: ");
                    year = int.Parse(Console.ReadLine());
                }
                if (month < 0 || month > 13)
                {

                }
            }
            DateTime thisDay = DateTime.Today;
            DateTime bihtday = DateTime.Parse(day + "." + month + "." + year + " 0:00:00");
            Console.WriteLine(bihtday);
            Console.ReadKey();
        }
    }
}
