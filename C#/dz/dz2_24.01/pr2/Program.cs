using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Программа для анализа делителей числа");
            Console.WriteLine("--------------------------------------");

            Console.Write("Пожалуйста, введите натуральное число: ");
            int number;
            while (!int.TryParse(Console.ReadLine(), out number) || number <= 0)
            {
                Console.Write("Ошибка! Введите целое положительное число: ");
            }

            List<int> divisors = new List<int>();
            for (int i = 1; i <= number; i++)
            {
                if (number % i == 0)
                    divisors.Add(i);
            }

            Console.WriteLine("\nа) Все делители числа " + number + ":");
            Console.WriteLine(string.Join(", ", divisors));

            int sum = 0;
            foreach (int divisor in divisors)
                sum += divisor;
            Console.WriteLine("\nб) Сумма всех делителей: " + sum);

            int evenSum = 0;
            foreach (int divisor in divisors)
                if (divisor % 2 == 0)
                    evenSum += divisor;
            Console.WriteLine("в) Сумма четных делителей: " + evenSum);

            Console.WriteLine("\nг) Количество всех делителей: " + divisors.Count);

            int oddCount = 0;
            foreach (int divisor in divisors)
                if (divisor % 2 != 0)
                    oddCount++;
            Console.WriteLine("д) Количество нечетных делителей: " + oddCount);

            Console.WriteLine("\nе) Всего делителей: " + divisors.Count +
                             ", из них четных: " + (divisors.Count - oddCount));

            Console.Write("\nж) Введите число d для сравнения: ");
            int d;
            while (!int.TryParse(Console.ReadLine(), out d))
                Console.Write("Ошибка! Введите целое число: ");

            int greaterCount = 0;
            foreach (int divisor in divisors)
                if (divisor > d)
                    greaterCount++;
            Console.WriteLine("   Количество делителей больше " + d + ": " + greaterCount);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
