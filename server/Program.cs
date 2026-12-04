using System;

namespace Lab4Server
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать в моё консольное приложение!");
            Console.WriteLine("ФИО: Трфимова Мария Алексеевна");
            Console.WriteLine("Группа: ИСП-242");
            Console.WriteLine();

            bool run = true;
            while (run)
            {
                Console.WriteLine("Меню:");
                Console.WriteLine("1 - Показать ФИО");
                Console.WriteLine("2 - Показать группу");
                Console.WriteLine("3 - Выход");
                Console.Write("Ваш выбор: ");

                string? input = Console.ReadLine();
                Console.WriteLine();

                switch (input)
                {
                    case "1":
                        Console.WriteLine("ФИО: Трафимова Мария Алексеевна");
                        break;
                    case "2":
                        Console.WriteLine("Группа: ИСП-242");
                        break;
                    case "3":
                        Console.WriteLine("Пока! Пока!");
                        run = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
                Console.WriteLine();
            }
        }
    }
}