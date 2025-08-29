using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz10_21._03
{
    
    class Program
    {
        static void Main()
        {
            string[] materials = {
            "Алюминий", "Сталь", "Медь", "Золото", "Серебро",
            "Титан", "Олово", "Цинк", "Никель", "Платина",
            "Свинец", "Железо", "Бронза", "Латунь", "Графит",
            "Кремний", "Магний", "Вольфрам", "Ванадий", "Хром",
            "Молибден", "Кобальт", "Кадмий", "Ртуть", "Висмут",
            "Цирконий", "Бериллий", "Германий", "Индий", "Иридий",
            "Осмий", "Палладий", "Родий", "Рутений", "Тантал",
            "Теллур", "Уран", "Церий", "Цезий", "Эрбий"
        };

            string[] resistorNames = {
            "R1", "R2", "R3", "R4", "R5", "R6", "R7", "R8", "R9", "R10",
            "R11", "R12", "R13", "R14", "R15", "R16", "R17", "R18", "R19", "R20"
        };

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("====================================");
                Console.WriteLine("         ВЫБЕРИТЕ ЗАДАЧУ           ");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Задача №365 (Плотность материалов)");
                Console.WriteLine("2. Задача №368 (Электрические сопротивления)");
                Console.WriteLine("0. Выход");
                Console.WriteLine("====================================");
                Console.Write("Ваш выбор: ");

                int choice;
                while (!int.TryParse(Console.ReadLine(), out choice) || choice < 0 || choice > 2)
                {
                    Console.Write("Ошибка! Введите 0, 1 или 2: ");
                }

                if (choice == 0) break;

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"ЗАДАЧА №{365 + choice - 1}");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("====================================");

                switch (choice)
                {
                    case 1:
                        MaterialDensityTask(materials);
                        break;
                    case 2:
                        ResistorsTask(resistorNames);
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

        static void MaterialDensityTask(string[] materials)
        {
            Console.WriteLine("Условие: Определение максимальной плотности материалов");

            Random rnd = new Random();
            var objects = new (string Name, string Material, double Mass, double Volume)[30];

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nСписок тел (Имя, Материал, Масса (кг), Объем (см³)):");
            for (int i = 0; i < 30; i++)
            {
                objects[i] = (
                    $"Тело_{i + 1}",
                    materials[rnd.Next(materials.Length)],
                    Math.Round(rnd.NextDouble() * 10 + 0.1, 2), // 0.1 - 10.1 кг
                    Math.Round(rnd.NextDouble() * 100 + 10, 2)  // 10 - 110 см³
                );
                Console.WriteLine($"{objects[i].Name}: {objects[i].Material}, {objects[i].Mass} кг, {objects[i].Volume} см³");
            }

            // Рассчитываем плотность для каждого тела (г/см³)
            var densities = objects.Select(o => new {
                Name = o.Name,
                Material = o.Material,
                Density = Math.Round(o.Mass * 1000 / o.Volume, 2) // переводим кг в г и делим на см³
            }).ToList();

            double maxDensity = densities.Max(d => d.Density);
            var maxDensityObjects = densities.Where(d => d.Density == maxDensity).ToList();

            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            Console.WriteLine("\nМаксимальная плотность:");
            foreach (var obj in maxDensityObjects)
            {
                Console.WriteLine($"{obj.Name}: {obj.Material}, {obj.Density} г/см³");
            }
            Console.ResetColor();
        }

        static void ResistorsTask(string[] resistorNames)
        {
            Console.WriteLine("Условие: Определение минимального тока в сопротивлениях");

            Random rnd = new Random();
            var resistors = new (string Name, double Voltage, double Resistance)[20];

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nНапряжения на сопротивлениях:");
            for (int i = 0; i < 20; i++)
            {
                resistors[i].Name = resistorNames[i];
                resistors[i].Voltage = Math.Round(rnd.NextDouble() * 100 + 1, 2); // 1-101 В
                Console.WriteLine($"{resistors[i].Name}: {resistors[i].Voltage} В");
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nСопротивления:");
            for (int i = 0; i < 20; i++)
            {
                resistors[i].Resistance = Math.Round(rnd.NextDouble() * 100 + 0.1, 2); // 0.1-100.1 Ом
                Console.WriteLine($"{resistors[i].Name}: {resistors[i].Resistance} Ом");
            }

            // Рассчитываем ток для каждого сопротивления
            var currents = resistors.Select(r => new {
                r.Name,
                Current = Math.Round(r.Voltage / r.Resistance, 4)
            }).OrderBy(c => c.Current).Take(3).ToList();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nТри минимальных тока:");
            for (int i = 0; i < currents.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {currents[i].Name}: {currents[i].Current} А");
            }
            Console.ResetColor();
        }
    }
}
