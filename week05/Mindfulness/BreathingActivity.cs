using System;
using System.Diagnostics;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public override void Run()
    {
        StartActivity();

        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < Duration)
        {
            int remaining = Duration - (int)timer.Elapsed.TotalSeconds;

            if (remaining <= 0)
                break;

            Console.WriteLine();
            Console.WriteLine("Breathe in...");

            ShowCountdown(Math.Min(4, remaining));

            remaining = Duration - (int)timer.Elapsed.TotalSeconds;

            if (remaining <= 0)
                break;

            Console.WriteLine("Breathe out...");

            ShowCountdown(Math.Min(4, remaining));
        }

        EndActivity();
    }
}