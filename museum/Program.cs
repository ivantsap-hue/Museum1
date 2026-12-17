using System;
using System.Text;

namespace Museum
{
    internal class Program
    {
        const int Capacity = 100;
        const int SectionCount = 5;

        static int[] ids = new int[Capacity];
        static string[] names = new string[Capacity];
        static string[] authors = new string[Capacity];
        static int[] years = new int[Capacity];
        static int[] sectionCodes = new int[Capacity];
        static double[] values = new double[Capacity];
        static string[] conditions = new string[Capacity];
        static bool[] exhibited = new bool[Capacity];

        static string[] sectionNames = { "Живопис", "Скульптура", "Зброя", "Монети", "Меблі" };

        static int count = 0;
        static int nextId = 1;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                if (choice == "1") AddExhibit();
                else if (choice == "2") ShowAllExhibits();
                else if (choice == "0") running = false;
                else Console.WriteLine("Невірний пункт меню.");
                Console.WriteLine();
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== МУЗЕЙ ===");
            Console.WriteLine("1 - додати експонат");
            Console.WriteLine("2 - показати всі експонати");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

        static void AddExhibit()
        {
            Console.WriteLine("Додавання ще не реалізовано.");
        }

        static void ShowAllExhibits()
        {
            if (count == 0)
            {
                Console.WriteLine("Експонатів немає.");
                return;
            }
            Console.WriteLine("№  Назва | Автор | Рік | Розділ | Вартість | Стан | Виставлений");
            for (int i = 0; i < count; i++)
            {
                string shown = exhibited[i] ? "так" : "ні";
                Console.WriteLine(ids[i] + "  " + names[i] + " | " + authors[i] + " | " + years[i]
                    + " | " + sectionNames[sectionCodes[i] - 1] + " | " + values[i].ToString("F2")
                    + " | " + conditions[i] + " | " + shown);
            }
        }
    }
}