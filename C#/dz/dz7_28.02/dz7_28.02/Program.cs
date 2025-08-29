using System;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] surnames = {
            "Иванов", "Петров", "Сидоров", "Козлов", "Смирнов",
    "Попов", "Новиков", "Орлов", "Лебедев", "Егоров",
    "Павлов", "Зайцев", "Яковлев", "Медов", "Титов",
    "Гусев", "Быков", "Львов", "Шилов", "Котов",
    "Жуков", "Сафов", "Чернов", "Белов", "Кравц",
    "Дубов", "Щукин", "Фомин", "Юдин", "Ларин"
        };

        string[] names = {
            "Алексей", "Борис", "Владимир", "Григорий", "Дмитрий",
            "Евгений", "Жан", "Зиновий", "Иван", "Кирилл",
            "Леонид", "Михаил", "Николай", "Олег", "Павел",
            "Роман", "Сергей", "Тимофей", "Ульян", "Федор"
        };

        string[] subjects = { "Математика", "Физика", "Химия", "История", "Литература" };

        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("====================================");
            Console.WriteLine("         МЕНЮ ВЫБОРА ЗАДАЧ         ");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Задача №347 (Успеваемость)");
            Console.WriteLine("2. Задача №339 (Группа людей)");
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
            Console.WriteLine($"ЗАДАЧА №{347 + choice - 1}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("====================================");

            switch (choice)
            {
                case 1:
                    Task347(surnames, subjects);
                    break;
                case 2:
                    Task339(surnames, names);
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

    static void Task347(string[] surnames, string[] subjects)
    {
        Console.WriteLine("Условие: Генерация оценок для учеников");
        Console.Write("Введите количество учеников (1-25): ");

        int studentCount;
        while (!int.TryParse(Console.ReadLine(), out studentCount) || studentCount < 1 || studentCount > 25)
        {
            Console.Write("Некорректный ввод. Введите число от 1 до 25: ");
        }

        Random rnd = new Random();
        var selectedSurnames = surnames.OrderBy(x => rnd.Next()).Take(studentCount).ToArray();
        string subject = subjects[rnd.Next(subjects.Length)];

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\nВыбран предмет: {subject}");
        Console.WriteLine($"Ученики: {string.Join(", ", selectedSurnames)}\n");

        int[,] grades = new int[studentCount, 7];
        double[] averages = new double[studentCount];
        int[] gradeCounts = new int[4];

        Console.WriteLine("Оценки учеников:");
        Console.WriteLine("Фамилия\t\tОценки\t\tСредний балл");
        Console.WriteLine("------------------------------------");

        for (int i = 0; i < studentCount; i++)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{selectedSurnames[i]}\t\t");

            int sum = 0;
            for (int j = 0; j < 7; j++)
            {
                grades[i, j] = rnd.Next(2, 6);
                sum += grades[i, j];
                gradeCounts[grades[i, j] - 2]++;
                Console.Write($"{grades[i, j]} ");
            }

            averages[i] = Math.Round((double)sum / 7, 2);
            Console.Write($"\t{averages[i]}");
            Console.WriteLine();
        }

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("\nИТОГОВАЯ СТАТИСТИКА:");
        Console.WriteLine($"Пятерок: {gradeCounts[3]}");
        Console.WriteLine($"Четверок: {gradeCounts[2]}");
        Console.WriteLine($"Троек: {gradeCounts[1]}");
        Console.WriteLine($"Двоек: {gradeCounts[0]}");
        Console.ResetColor();
    }

    static void Task339(string[] surnames, string[] names)
    {
        Console.WriteLine("Условие: Анализ группы людей");
        Console.Write("Введите количество людей (0-12): ");

        int peopleCount;
        while (!int.TryParse(Console.ReadLine(), out peopleCount) || peopleCount < 0 || peopleCount > 12)
        {
            Console.Write("Некорректный ввод. Введите число от 0 до 12: ");
        }

        if (peopleCount == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nВ группе нет людей");
            Console.ResetColor();
            return;
        }

        Console.Write("Введите текущий год (1970-2020): ");
        int currentYear;
        while (!int.TryParse(Console.ReadLine(), out currentYear) || currentYear < 1970 || currentYear > 2020)
        {
            Console.Write("Некорректный ввод. Введите год от 1970 до 2020: ");
        }

        Random rnd = new Random();
        var selectedPeople = new (string Surname, string Name, int BirthYear)[peopleCount];

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\nСписок людей:");
        for (int i = 0; i < peopleCount; i++)
        {
            selectedPeople[i] = (
                surnames[rnd.Next(surnames.Length)],
                names[rnd.Next(names.Length)],
                rnd.Next(1970, 2021)
            );
            Console.WriteLine($"{selectedPeople[i].Surname} {selectedPeople[i].Name}, {selectedPeople[i].BirthYear} г.р.");
        }

        int over16 = selectedPeople.Count(p => currentYear - p.BirthYear > 16);
        var after2004 = selectedPeople.Where(p => p.BirthYear > 2004).ToList();
        double avgAge = selectedPeople.Average(p => currentYear - p.BirthYear);

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("\nИТОГОВАЯ СТАТИСТИКА:");
        Console.WriteLine($"a) Людей старше 16 лет: {over16}");
        Console.WriteLine($"b) Родились после 2004 года: {after2004.Count}");
        foreach (var person in after2004)
        {
            Console.WriteLine($"   {person.Surname} {person.Name}");
        }
        Console.WriteLine($"c) Средний возраст группы: {Math.Round(avgAge, 1)} лет");
        Console.ResetColor();
    }
}