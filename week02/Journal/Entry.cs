using System;
namespace JournalApp;
public class Entry
{
    // These variables store information about one journal entry.
    public string Date { get; set; }
    public string Prompt { get; set; }
    public string Response { get; set; }
    public string Mood { get; set; }

    // Constructor: creates a new journal entry.
    public Entry(string date, string prompt, string response, string mood)
    {
        Date = date;
        Prompt = prompt;
        Response = response;
        Mood = mood;
    }

    // Required for JSON deserialization.
    public Entry()
    {
        Date = "";
        Prompt = "";
        Response = "";
        Mood = "";
    }

    // Extra feature: counts the words in the response.
    public int GetWordCount()
    {
        if (string.IsNullOrWhiteSpace(Response))
        {
            return 0;
        }

        string[] words = Response.Split(
            new char[] { ' ', '\r', '\n', '\t' },
            StringSplitOptions.RemoveEmptyEntries
        );

        return words.Length;
    }

    // Displays one journal entry.
    public void Display()
    {
        Console.WriteLine("------------------------------------");
        Console.WriteLine($"Date: {Date}");
        Console.WriteLine($"Prompt: {Prompt}");
        Console.WriteLine($"Response: {Response}");
        Console.WriteLine($"Mood: {Mood}");
        Console.WriteLine($"Word Count: {GetWordCount()}");
        Console.WriteLine("------------------------------------");
    }
}