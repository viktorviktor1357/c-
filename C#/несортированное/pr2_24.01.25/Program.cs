using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr2_24._01._25
{
    internal class Program
    {
        internal class Task
        {
            public string Number { get; set; }
            public delegate void Taskfn();
            public Taskfn Func { get; set; }
            public Task(string number, Taskfn func)
            {
                this.Number = number;
                Func = func;
            }
        }
        static void Task1()
        {
            Console.WriteLine("Задача 1. Введите два числа:");
            double a = double.Parse(Console.ReadLine());
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine($"Сумма:{a + b} \n Разность:{a-b}\n Произведение:{a*b}\n Частное:{a / b}\n");

        }
        static void Task2()
        {
            Console.WriteLine("Задача 2. Введите трехзначное число:");
            int c = int.Parse(Console.ReadLine());
            if (c.ToString().Length == 3)
            {
                Console.WriteLine($"Справа налево и поделенное на 2: {int.Parse(string.Join("",c.ToString().Reverse()))/2.0} \n ");
            }
            else
            {
                Console.WriteLine("Ошибка!");
            }

        }
        static void Task3()
        {
            Console.WriteLine("Задача 3. Введите натуральное число n:");
            int e = int.Parse(Console.ReadLine());
            if (e > 999)
            {
                Console.WriteLine($"Число сотен: {e/100} \n  Число тысяч: {e / 1000}");
            }
            else
            {
                Console.WriteLine("Ошибка!");
            }

        }
        static void Task4()
        {
            Console.WriteLine("Задача 4. Введите двузначное число и любое цифру N:");
            int a = int.Parse(Console.ReadLine());
            int n = int.Parse(Console.ReadLine());
            if (a > 99 || a < 10 || n > 9 || n < 0){ Console.WriteLine("Ошибка!"); return; }
            Console.WriteLine($"Входит цифра 3? {a.ToString().Contains("3")} \n Входит ли N?{a.ToString().Contains(n.ToString())}");

        }
        static void Task5()
        {
            Console.WriteLine("Задача 5. Введите трехзначное число:");
            int a = int.Parse(Console.ReadLine());
            if (a > 999 || a < 100) { Console.WriteLine("Ошибка!"); return; }
            int[] arr = a.ToString().ToCharArray().Select(char.ToString).Select(int.Parse).ToArray();
            Console.WriteLine($"а)больше первая или последняя: {(arr[0] > arr[2] ? "первая": "последняя")} \n б)больше первая или вторая: {(arr[0] > arr[1] ? "первая" : "вторая")} \n" +
                $"в)больше вторая или последняя: {(arr[1] > arr[2] ? "вторая" : "последняя")} \n г)Произведение его цифр: {(arr[0]*arr[1]*arr[2])}");

        }
        static void Task6()
        {
            Console.WriteLine("Задача 6. Введите четырёхзначное число:");
            int a = int.Parse(Console.ReadLine());
            if (a < 1000 || a > 9999) { Console.WriteLine("Ошибка!"); return ; }
            int[] arr = a.ToString().ToCharArray().Select(char.ToString).Select(int.Parse).ToArray();
            int[] arrdev = (a/2).ToString().ToCharArray().Select(char.ToString).Select(int.Parse).ToArray();
            Console.WriteLine($"а) число единиц в нём: {a%10} \n б) число десятков в нём: {a/10%10} \n в) сумма цифр: {(arr[0] + arr[1]+ arr[2]+ arr[3])} \n" +
                $"г) произведение его цифр:{(arr[0] * arr[1] * arr[2] * arr[3])}  \n д) уменьшение в 2 раза и произведение его цифр: {(arrdev[0] * arrdev[1] * arrdev[2] * arrdev[3])}");
        }
        static void Task7() {
            Console.WriteLine("Задача 7. Введите значения основания и высота равнобедренной трапеции, для нахождения периметра:");
            double a = double.Parse(Console.ReadLine());
            double b = double.Parse(Console.ReadLine());
            double h = double.Parse(Console.ReadLine());
            Console.WriteLine($"Площадь(так как периметр нельзя найти с такими данными:)  ): {h*(a+b)/2}");
        }
        static void Task8()
        {
            Console.WriteLine("Задача 8. Введите координаты на плоскости двух точек, для вычисления расстояния между ними:");
            double a1 = double.Parse(Console.ReadLine());
            double b1 = double.Parse(Console.ReadLine());
            double a2 = double.Parse(Console.ReadLine());
            double b2 = double.Parse(Console.ReadLine());
            Console.WriteLine($"Расстояние: {Math.Sqrt(Math.Pow(Math.Abs(a1-a2),2)+ Math.Pow(Math.Abs(b1-b2),2))}");
        }

        static void Task9() {
            Console.WriteLine("Задача 9. Введите площадь круга и равностороннего треугольника:");
            Console.WriteLine("Площадь круга:");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Площадь равностороннего треугольника:");
            double b = double.Parse(Console.ReadLine());
            double r2 = Math.Sqrt((4 * b) / Math.Sqrt(3));
            double r = Math.Sqrt(b / Math.PI);
            Console.WriteLine($"а) умещается ли треугольник в круге? {4*Math.PI*b<=Math.Pow(3,3/2)*a} \n " +
                $"б) умещается ли круг в треугольнике {r <= (a * Math.Sqrt(3)) / 6}");

        }
        static void Task10()
        {
            Console.WriteLine("Задача 10. Введите 3 стороны треугольника a, b, и c:");
            Console.WriteLine("Сторона a:");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Сторона b:");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("Сторона c:");
            double c = double.Parse(Console.ReadLine());
            Console.WriteLine($"Равносторонний? {a == b && a == c} \n Равнобедренный? {a == b || a == c || b == c}");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Практическая работа 2");
                Task[] tasks = {
                new Task("Задача 1", Task1),
                new Task("Задача 2", Task2),
                new Task("Задача 3", Task3),
                new Task("Задача 4", Task4),
                new Task("Задача 5", Task5),
                new Task("Задача 6", Task6),
                new Task("Задача 7", Task7),
                new Task("Задача 8", Task8),
                new Task("Задача 9", Task9),
                new Task("Задача 10", Task10)
                };
            bool flag = true; while(flag){
                for (int i = 0; i < tasks.Length; i++)
                {
                    Console.WriteLine($"{i + 1} - {tasks[i].Number}");
                }
                Console.WriteLine("Выберите номер задачи:");
                int index = int.Parse(Console.ReadLine()) - 1;
                tasks[index].Func();
                Console.WriteLine("Желаете продолжить? да/нет");
                if (Console.ReadLine() == "да") { }
                else { flag = false; }
            }

        }
    }
}

