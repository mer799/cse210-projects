using System;
using System.Threading;

public abstract class MindfulnessActivity
{
    // Private member variables for encapsulation.
    private string _activityName;
    private string _description;
    private int _duration;

    // Properties that allow derived classes to access shared information.
    public string ActivityName
    {
        get { return _activityName; }
    }

    public int Duration
    {
        get { return _duration; }
    }

    // Constructor.
    public MindfulnessActivity(string activityName, string description)
    {
        _activityName = activityName;
        _description = description;
        _duration = 0;
    }

    // Common starting message for every activity.
    protected void StartActivity()
    {
        Console.Clear();

        Console.WriteLine($"Welcome to the {_activityName}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        Console.Write("How long, in seconds, would you like for your session? ");

        while (!int.TryParse(Console.ReadLine(), out _duration) || _duration <= 0)
        {
            Console.Write("Please enter a positive number of seconds: ");
        }

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    // Common ending message for every activity.
    protected void EndActivity()
    {
        Console.WriteLine();
        Console.WriteLine("Well done! You have done a great job.");
        ShowSpinner(2);

        Console.WriteLine();
        Console.WriteLine($"You have completed the {_activityName}.");
        Console.WriteLine($"Duration: {_duration} seconds.");

        ShowSpinner(3);

        Console.WriteLine();
        Console.WriteLine("Press Enter to return to the menu.");
        Console.ReadLine();
    }

    // Spinner animation for pauses.
    protected void ShowSpinner(int seconds)
    {
        char[] animation = { '|', '/', '-', '\\' };

        DateTime startTime = DateTime.Now;
        int index = 0;

        while ((DateTime.Now - startTime).TotalSeconds < seconds)
        {
            Console.Write(animation[index]);
            Thread.Sleep(250);
            Console.Write("\b \b");

            index = (index + 1) % animation.Length;
        }
    }

    // Countdown animation.
    protected void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    // Countdown with a breathing message.
    protected void ShowBreathingCountDown(string message, int seconds)
    {
        Console.WriteLine();
        Console.WriteLine(message);
        ShowCountDown(seconds);
    }

    // Every derived activity must implement its own Run method.
    public abstract void Run();
}