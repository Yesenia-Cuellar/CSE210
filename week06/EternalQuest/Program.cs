
using System;

class Program
{
    static void Main(string[] args)
    {
        // Creativity and extra features:
        // I added a level system based on the user's total points.
        // Users advance through four levels as they accomplish goals.
        // This feature adds motivation and makes the program more engaging.

        GoalManager manager = new GoalManager();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\nEternal Quest Program");
            Console.WriteLine("----------------------");
            Console.WriteLine("1. Display Score");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Create New Goal");
            Console.WriteLine("4. Record Event");
            Console.WriteLine("5. Save or Load Goals");
            Console.WriteLine("6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    manager.DisplayScore();
                    break;

                case "2":
                    manager.ListGoals();
                    break;

                case "3":
                    manager.CreateGoal();
                    break;

                case "4":
                    manager.RecordEvent();
                    break;

                case "5":
                    Console.WriteLine("\n1. Save Goals");
                    Console.WriteLine("2. Load Goals");
                    Console.Write("Select an option: ");

                    string fileChoice = Console.ReadLine() ?? "";

                    if (fileChoice == "1")
                    {
                        manager.SaveGoals();
                    }
                    else if (fileChoice == "2")
                    {
                        manager.LoadGoals();
                    }
                    else
                    {
                        Console.WriteLine("Invalid option.");
                    }

                    break;

                case "6":
                    running = false;
                    Console.WriteLine("Goodbye! Keep working toward your goals!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please select a number from 1 to 6.");
                    break;
            }
        }
    }
}
