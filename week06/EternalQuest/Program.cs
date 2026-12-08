using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        // CREATIVE FEATURE:
        // The program includes a level system that rewards users
        // as they earn points and progress on their eternal quest.
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========== ETERNAL QUEST ==========");
            Console.WriteLine($"Your Score: {manager.GetScore()}");
            Console.WriteLine($"Your Level: {GetLevel(manager.GetScore())}");

            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Goal Progress");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Quit");

            Console.Write("Select an option: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    CreateGoal(manager);
                    break;

                case "2":
                    manager.DisplayGoals();
                    break;

                case "3":
                    manager.DisplayGoals();
                    Console.Write("Enter goal number: ");

                    if (int.TryParse(Console.ReadLine(), out int number))
                    {
                        manager.RecordGoal(number);
                    }
                    else
                    {
                        Console.WriteLine("Please enter a valid number.");
                    }
                    break;

                case "4":
                    Console.Write("Enter filename: ");
                    string saveFile = Console.ReadLine() ?? "";
                    if (!string.IsNullOrWhiteSpace(saveFile))
                    {
                        manager.SaveGoals(saveFile);
                    }
                    break;

                case "5":
                    Console.Write("Enter filename: ");
                    string loadFile = Console.ReadLine() ?? "";
                    if (!string.IsNullOrWhiteSpace(loadFile))
                    {
                        manager.LoadGoals(loadFile);
                    }
                    break;

                case "6":
                    running = false;
                    Console.WriteLine("Thank you for playing Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nChoose Goal Type:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Enter your choice: ");
        string choice = Console.ReadLine() ?? "";

        Console.Write("Enter goal name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter goal description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Enter points: ");
        if (!int.TryParse(Console.ReadLine(), out int points) || points < 0)
        {
            Console.WriteLine("Please enter a valid non-negative point value.");
            return;
        }

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(description))
        {
            Console.WriteLine("Goal name and description cannot be empty.");
            return;
        }

        if (choice == "1")
        {
            manager.AddGoal(new SimpleGoal(name, description, points));
        }
        else if (choice == "2")
        {
            manager.AddGoal(new EternalGoal(name, description, points));
        }
        else if (choice == "3")
        {
            Console.Write("How many times must you complete this goal? ");

            if (!int.TryParse(Console.ReadLine(), out int target) || target <= 0)
            {
                Console.WriteLine("Please enter a positive number.");
                return;
            }

            Console.Write("Enter bonus points: ");

            if (!int.TryParse(Console.ReadLine(), out int bonus) || bonus < 0)
            {
                Console.WriteLine("Please enter valid bonus points.");
                return;
            }

            manager.AddGoal(
                new ChecklistGoal(name, description, points, target, bonus)
            );
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.WriteLine("Goal created successfully!");
    }

    // Every 500 points earns another level.
    static int GetLevel(int score)
    {
        return (score / 500) + 1;
    }
}