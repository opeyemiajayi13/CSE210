using System;

class Program
{
    static void Main(string[] args)
    {
        int completedActivities = 0;

        bool running = true;

        // Creativity and Exceeding Requirements:
        // I added a session summary that tracks completed activities.
        // I also added extra random prompts, input validation,
        // and a timed listing feature so users can enter items
        // only while their activity time is running.

        while (running)
        {
            Console.Clear();

            Console.WriteLine("Welcome to the Mindfulness Program!");
            Console.WriteLine();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Start Breathing Activity");
            Console.WriteLine("2. Start Reflection Activity");
            Console.WriteLine("3. Start Listing Activity");
            Console.WriteLine("4. View Session Summary");
            Console.WriteLine("5. Quit");

            Console.Write("\nSelect a choice from the menu: ");

            string choice = Console.ReadLine();

            Activity activity = null;

            switch (choice)
            {
                case "1":
                    activity = new BreathingActivity();
                    break;

                case "2":
                    activity = new ReflectionActivity();
                    break;

                case "3":
                    activity = new ListingActivity();
                    break;

                case "4":
                    Console.WriteLine();
                    Console.WriteLine("Session Summary");
                    Console.WriteLine("-----------------------");
                    Console.WriteLine($"Activities completed: {completedActivities}");
                    Console.WriteLine();
                    Console.WriteLine("Press Enter to return to the menu.");
                    Console.ReadLine();
                    continue;

                case "5":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    Console.ReadLine();
                    continue;
            }

            if (activity != null)
            {
                activity.Run();
                completedActivities++;

                Console.WriteLine();
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
            }
        }

        Console.WriteLine();
        Console.WriteLine("Thank you for using the Mindfulness Program!");
        Console.WriteLine($"You completed {completedActivities} activities.");
    }
}