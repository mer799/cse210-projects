using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

public class ListingActivity : MindfulnessActivity
{
    private List<string> _prompts;
    private Random _random;

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _random = new Random();

        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?",
            "What are some things that make you happy?",
            "What are some good things that happened to you recently?",
            "What talents or skills are you grateful for?"
        };
    }

    public override void Run()
    {
        StartActivity();

        Console.WriteLine();
        Console.WriteLine("Consider the following prompt:");

        string prompt = _prompts[_random.Next(_prompts.Count)];

        Console.WriteLine();
        Console.WriteLine($"--- {prompt} ---");

        Console.WriteLine();
        Console.WriteLine("Prepare to begin listing items.");
        ShowCountDown(5);

        Console.WriteLine();
        Console.WriteLine("Start listing your answers.");
        Console.WriteLine("Press Enter after each item.");

        int itemCount = 0;
        List<string> items = new List<string>();

        StringBuilder currentItem = new StringBuilder();

        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < Duration)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    string item = currentItem.ToString().Trim();

                    if (!string.IsNullOrWhiteSpace(item))
                    {
                        items.Add(item);
                        itemCount++;

                        Console.WriteLine();
                        Console.WriteLine($"Item {itemCount} recorded.");

                        currentItem.Clear();
                    }
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (currentItem.Length > 0)
                    {
                        currentItem.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    currentItem.Append(key.KeyChar);
                    Console.Write(key.KeyChar);
                }
            }
            else
            {
                Thread.Sleep(50);
            }
        }

        timer.Stop();

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("Time is up!");

        Console.WriteLine();
        Console.WriteLine($"You listed {itemCount} items.");

        if (items.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Your listed items:");

            foreach (string item in items)
            {
                Console.WriteLine($"- {item}");
            }
        }

        EndActivity();
    }
}