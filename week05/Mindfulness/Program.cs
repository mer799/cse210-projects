using System;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("       MINDFULNESS PROGRAM");
            Console.WriteLine("================================");
            Console.WriteLine();

            Console.WriteLine("Welcome! Take a moment for yourself.");
            Console.WriteLine();

            Console.WriteLine("Please select an activity:");
            Console.WriteLine();

            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Reflection Activity");
            Console.WriteLine("3. Listing Activity");
            Console.WriteLine("4. View Activity History");
            Console.WriteLine("5. View Activity Statistics");
            Console.WriteLine("6. Quit");
            Console.WriteLine();

            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            MindfulnessActivity activity = null;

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
                    ActivityLog.ShowHistory();
                    break;

                case "5":
                    ActivityLog.ShowStatistics();
                    break;

                case "6":
                    running = false;
                    Console.WriteLine();
                    Console.WriteLine("Thank you for using the Mindfulness Program!");
                    Console.WriteLine("Remember to take care of yourself. Goodbye!");
                    break;

                default:
                    Console.WriteLine();
                    Console.WriteLine("Invalid choice. Please select 1 to 6.");
                    Console.WriteLine("Press Enter to try again.");
                    Console.ReadLine();
                    break;
            }

            if (activity != null)
            {
                activity.Run();

                // CREATIVITY AND EXCEEDING REQUIREMENTS:
                // I added a permanent activity history system.
                // Completed activities are saved to a text file with
                // their names, dates, and durations.
                // I also added an activity statistics feature that
                // calculates completed sessions and total mindfulness time.
                // The reflection activity also shuffles questions so that
                // all available questions are used before any repeat.
                // The listing activity stores and displays the user's answers.
                // These additional features make the program more useful
                // than the basic requirements of the assignment.

                ActivityLog.SaveActivity(
                    activity.ActivityName,
                    activity.Duration
                );
            }
        }
    }
}