using System;
using System.IO;
namespace JournalApp;


class Program
{
    // Random generator for selecting journal prompts.
    private static Random random = new Random();

    // Eight different journal prompts.
    private static string[] prompts =
    {
        "What was the best part of my day?",
        "Who was the most interesting person I interacted with today?",
        "What is one thing I learned today?",
        "What made me smile today?",
        "What challenge did I overcome today?",
        "How did I see the hand of the Lord in my life today?",
        "What is one thing I am grateful for?",
        "If I could change one thing about today, what would it be?"
    };

    static void Main(string[] args)
    {
        Journal journal = new Journal();

        Console.WriteLine("====================================");
        Console.WriteLine("       MY PERSONAL JOURNAL");
        Console.WriteLine("====================================");
        Console.WriteLine("Welcome! Take a moment to reflect on your day.");

        bool running = true;

        while (running)
        {
            Console.WriteLine("\nPlease select an option:");
            Console.WriteLine("1. Write a new journal entry");
            Console.WriteLine("2. Display the journal");
            Console.WriteLine("3. Save the journal to a file");
            Console.WriteLine("4. Load the journal from a file");
            Console.WriteLine("5. Exit");

            Console.Write("\nEnter your choice: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    WriteEntry(journal);
                    break;

                case "2":
                    journal.DisplayEntries();
                    break;

                case "3":
                    SaveJournal(journal);
                    break;

                case "4":
                    LoadJournal(journal);
                    break;

                case "5":
                    running = false;
                    Console.WriteLine("\nThank you for using My Personal Journal!");
                    Console.WriteLine("Keep reflecting. Keep growing!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please select 1 to 5.");
                    break;
            }
        }
    }

    // Writes a new journal entry using a random prompt.
    static void WriteEntry(Journal journal)
    {
        Console.WriteLine("\n--- NEW JOURNAL ENTRY ---");

        // Selects a random question.
        int index = random.Next(prompts.Length);

        string selectedPrompt = prompts[index];

        Console.WriteLine("\nToday's journal prompt:");
        Console.WriteLine(selectedPrompt);

        Console.Write("\nYour response: ");
        string response = Console.ReadLine() ?? "";

        while (string.IsNullOrWhiteSpace(response))
        {
            Console.Write("Your response cannot be empty. Please try again: ");
            response = Console.ReadLine() ?? "";
        }

        Console.Write("\nHow are you feeling today? ");
        string mood = Console.ReadLine() ?? "";

        // Automatically records the current date and time.
        string date = DateTime.Now.ToString("dddd, MMMM dd, yyyy h:mm tt");

        // Creates an Entry object.
        Entry newEntry = new Entry(date, selectedPrompt, response, mood);

        // Adds the entry to the journal.
        journal.AddEntry(newEntry);

        Console.WriteLine($"You wrote {newEntry.GetWordCount()} words.");
    }

    // Saves the journal to a JSON file.
    static void SaveJournal(Journal journal)
    {
        Console.Write("\nEnter a filename to save your journal: ");
        string filename = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Filename cannot be empty.");
            return;
        }

        if (Path.GetExtension(filename) == "")
        {
            filename += ".json";
        }

        try
        {
            journal.SaveToFile(filename);
            Console.WriteLine($"Saved to: {Path.GetFullPath(filename)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving journal: {ex.Message}");
        }
    }

    // Loads a journal from a JSON file.
    static void LoadJournal(Journal journal)
    {
        Console.Write("\nEnter the filename to load: ");
        string filename = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Filename cannot be empty.");
            return;
        }

        if (Path.GetExtension(filename) == "")
        {
            filename += ".json";
        }

        try
        {
            journal.LoadFromFile(filename);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("File not found. Please check the filename.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading journal: {ex.Message}");
        }
    }

    /*
     * CREATIVITY AND EXCEEDING REQUIREMENTS:
     *
     * 1. Added mood tracking to each journal entry.
     * 2. Added a word counter to help users track their writing.
     * 3. Added eight journal prompts instead of the required five.
     * 4. Used JSON storage for structured and reliable file saving.
     * 5. Automatically recorded the date and time of each entry.
     * 6. Prevented users from saving an empty journal response.
     *
     * These features improve the journaling experience beyond
     * the basic requirements of the assignment.
     */
}