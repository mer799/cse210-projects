using System;
using System.IO;

public class ActivityLog
{
    private static readonly string _fileName = "mindfulness-history.txt";

    // Save a completed activity to the history file.
    public static void SaveActivity(string activityName, int duration)
    {
        string entry =
            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {activityName} | {duration} seconds";

        File.AppendAllText(_fileName, entry + Environment.NewLine);
    }

    // Display all saved activity sessions.
    public static void ShowHistory()
    {
        Console.Clear();

        Console.WriteLine("===== ACTIVITY HISTORY =====");
        Console.WriteLine();

        if (!File.Exists(_fileName))
        {
            Console.WriteLine("No activities have been recorded yet.");
        }
        else
        {
            string[] entries = File.ReadAllLines(_fileName);

            if (entries.Length == 0)
            {
                Console.WriteLine("No activities have been recorded yet.");
            }
            else
            {
                foreach (string entry in entries)
                {
                    Console.WriteLine(entry);
                }
            }
        }

        Console.WriteLine();
        Console.WriteLine("Press Enter to return to the menu.");
        Console.ReadLine();
    }

    // Display statistics from the saved history.
    public static void ShowStatistics()
    {
        Console.Clear();

        Console.WriteLine("===== ACTIVITY STATISTICS =====");
        Console.WriteLine();

        if (!File.Exists(_fileName))
        {
            Console.WriteLine("You have not completed any activities yet.");
        }
        else
        {
            string[] entries = File.ReadAllLines(_fileName);

            int breathingCount = 0;
            int reflectionCount = 0;
            int listingCount = 0;
            int totalSeconds = 0;

            foreach (string entry in entries)
            {
                if (entry.Contains("Breathing Activity"))
                {
                    breathingCount++;
                }
                else if (entry.Contains("Reflection Activity"))
                {
                    reflectionCount++;
                }
                else if (entry.Contains("Listing Activity"))
                {
                    listingCount++;
                }

                string[] parts = entry.Split('|');

                if (parts.Length >= 3)
                {
                    string durationText = parts[2]
                        .Replace("seconds", "").Trim();

                    if (int.TryParse(durationText, out int duration))
                    {
                        totalSeconds += duration;
                    }
                }
            }

            Console.WriteLine($"Total completed activities: {entries.Length}");
            Console.WriteLine($"Breathing sessions: {breathingCount}");
            Console.WriteLine($"Reflection sessions: {reflectionCount}");
            Console.WriteLine($"Listing sessions: {listingCount}");
            Console.WriteLine($"Total mindfulness time: {totalSeconds} seconds");
            Console.WriteLine($"Total mindfulness time: {totalSeconds / 60.0:F1} minutes");
        }

        Console.WriteLine();
        Console.WriteLine("Press Enter to return to the menu.");
        Console.ReadLine();
    }
}