using System;
using System.Collections.Generic;
using System.Diagnostics;

public class ReflectionActivity : MindfulnessActivity
{
    private List<string> _prompts;
    private List<string> _questions;
    private Random _random;

    public ReflectionActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
        _random = new Random();

        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless.",
            "Think of a time when you overcame a difficult challenge.",
            "Think of a time when you made someone happy."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different from other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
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
        Console.WriteLine("Take a moment to think about your experience.");
        ShowSpinner(5);

        Stopwatch timer = Stopwatch.StartNew();

        // Shuffle questions so each one appears before any repeats.
        List<string> availableQuestions = new List<string>(_questions);

        while (timer.Elapsed.TotalSeconds < Duration)
        {
            if (availableQuestions.Count == 0)
            {
                availableQuestions = new List<string>(_questions);
            }

            int index = _random.Next(availableQuestions.Count);
            string question = availableQuestions[index];

            availableQuestions.RemoveAt(index);

            Console.WriteLine();
            Console.WriteLine(question);
            Console.WriteLine();

            int remaining = Duration - (int)timer.Elapsed.TotalSeconds;

            if (remaining <= 0)
            {
                break;
            }

            int pauseTime = Math.Min(5, remaining);

            ShowSpinner(pauseTime);
        }

        timer.Stop();

        EndActivity();
    }
}