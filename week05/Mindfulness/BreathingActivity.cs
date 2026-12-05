using System;
using System.Diagnostics;

public class BreathingActivity : MindfulnessActivity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public override void Run()
    {
        StartActivity();

        Console.WriteLine();
        Console.WriteLine("Follow the instructions below.");
        Console.WriteLine("Relax your body and focus on your breathing.");

        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < Duration)
        {
            int remaining = Duration - (int)timer.Elapsed.TotalSeconds;

            if (remaining <= 0)
            {
                break;
            }

            int breathInTime = Math.Min(4, remaining);

            ShowBreathingCountDown("Breathe in...", breathInTime);

            if (timer.Elapsed.TotalSeconds >= Duration)
            {
                break;
            }

            remaining = Duration - (int)timer.Elapsed.TotalSeconds;

            if (remaining <= 0)
            {
                break;
            }

            int breathOutTime = Math.Min(4, remaining);

            ShowBreathingCountDown("Breathe out...", breathOutTime);
        }

        timer.Stop();

        EndActivity();
    }
}