using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleAppTest
{
    internal class Program
    {
        static readonly MenuOption[] menuOptions = {
            new MenuOption("Számok listázása", ListNumbers),
            new MenuOption("Szám hozzáadása", AddNumber),
            new MenuOption("Legnagyobb szám", () => { Console.WriteLine($"Legnagyobb szám: {numbersList.Min()}"); }),
            new MenuOption("Legkisebb szám", () => { Console.WriteLine($"Legkisebb szám: {numbersList.Max()}"); }),
            new MenuOption("Szám törlése", DeleteNumber),
            new MenuOption("Kilépés", () => { Environment.Exit(0); })
        };
        static List<int> numbersList = new List<int>();
        static readonly Random rng = new Random();
        static void Main(string[] args)
        {
            for (int i = 0; i < 10; i++) numbersList.Add(rng.Next(1, 10));
            while (true)
            {
                for (int i = 0; i < menuOptions.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {menuOptions[i].Name}");
                }
                int chosenNumber = 0;
                Console.Write("Válassz: ");
                if (int.TryParse(Console.ReadLine(), out chosenNumber) && chosenNumber > 0 && chosenNumber <= menuOptions.Length)
                {
                    menuOptions[chosenNumber - 1].Callback();
                }
                else Console.WriteLine("\nHelytelen szám!");
                Console.WriteLine();
            }
        }
        static void ListNumbers()
        {
            Console.WriteLine(string.Join(", ", numbersList));
        }
        static void AddNumber()
        {
            int number;
            Console.Write("Szám, amit hozzá akarsz adni: ");
            if (int.TryParse(Console.ReadLine(), out number))
            {
                Console.WriteLine($"\nHozzáadva: {number}");
                numbersList.Add(number);
            }
            else Console.WriteLine("\nHelytelen szám!");
        }
        static void DeleteNumber()
        {
            int number;
            Console.Write("Szám, törölni akarsz: ");
            if (int.TryParse(Console.ReadLine(), out number) && numbersList.Contains(number))
            {
                Console.WriteLine($"\nTörölve: {number}");
                numbersList.Remove(number);
            }
            else Console.WriteLine("\nHelytelen szám!");
        }
    }

    struct MenuOption
    {
        public string Name { get; set; }
        public Action Callback { get; set; }
        public MenuOption(string name, Action callback)
        {
            Name = name;
            Callback = callback;
        }
    }
}
