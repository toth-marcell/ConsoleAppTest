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
            new MenuOption("Legnagyobb szám", () => { Console.WriteLine($"\nLegnagyobb szám: {numbersList.Max()}"); }),
            new MenuOption("Legkisebb szám", () => { Console.WriteLine($"\nLegkisebb szám: {numbersList.Min()}"); }),
            new MenuOption("Szám törlése", DeleteNumber),
            new MenuOption("Kilépés", () => { Environment.Exit(0); })
        };
        static List<int> numbersList = new List<int>();
        static readonly Random rng = new Random();
        static void Main(string[] args)
        {
            for (int i = 0; i < 10; i++) numbersList.Add(rng.Next(1, 10));
            while (true) ShowMenu();
        }
        static void ShowMenu()
        {
            for (int i = 0; i < menuOptions.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {menuOptions[i].Name}");
            }
            Console.Write("Válassz: ");
            if (int.TryParse(Console.ReadLine(), out int chosenNumber) && chosenNumber > 0 && chosenNumber <= menuOptions.Length)
            {
                menuOptions[chosenNumber - 1].Execute();
            }
            else Console.WriteLine("\nHelytelen szám!");
            Console.WriteLine();
        }
        static void ListNumbers()
        {
            Console.WriteLine();
            Console.WriteLine(string.Join(", ", numbersList));
        }
        static void AddNumber()
        {
            Console.Write("\nSzám, amit hozzá akarsz adni: ");
            if (int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine($"\nHozzáadva: {number}");
                numbersList.Add(number);
            }
            else Console.WriteLine("\nHelytelen szám!");
        }
        static void DeleteNumber()
        {
            int number;
            Console.Write("\nSzám, törölni akarsz: ");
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
        public Action Execute { get; set; }
        public MenuOption(string name, Action execute)
        {
            Name = name;
            Execute = execute;
        }
    }
}
