using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
namespace JournalApp;


public class Journal
{
    // A private list stores all journal entries.
    private List<Entry> _entries = new List<Entry>();

    // Adds a new entry to the journal.
    public void AddEntry(Entry entry)
    {
        _entries.Add(entry);
        Console.WriteLine("Your journal entry has been added successfully!");
    }

    // Displays all entries in the journal.
    public void DisplayEntries()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("Your journal is currently empty.");
            return;
        }

        Console.WriteLine("\nYOUR JOURNAL ENTRIES\n");

        foreach (Entry entry in _entries)
        {
            entry.Display();
        }

        Console.WriteLine($"Total Entries: {_entries.Count}");
    }

    // Saves the complete journal to a JSON file.
    public void SaveToFile(string filename)
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(_entries, options);

        File.WriteAllText(filename, json);

        Console.WriteLine("Journal saved successfully!");
    }

    // Loads a journal from a JSON file.
    // This replaces the entries currently in memory.
    public void LoadFromFile(string filename)
    {
        string json = File.ReadAllText(filename);

        List<Entry> loadedEntries =
            JsonSerializer.Deserialize<List<Entry>>(json) ?? new List<Entry>();

        _entries = loadedEntries;

        Console.WriteLine("Journal loaded successfully!");
        Console.WriteLine($"Number of entries loaded: {_entries.Count}");
    }
}