using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _items;
    private Random _random;

    public ListingActivity()
        : base("Listing",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _random = new Random();

        _items = new List<string>();

        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?",
            "What are some things that make you happy?",
            "What are some blessings in your life?"
        };
    }

    public override void Run()
    {
        StartActivity();

        _items.Clear();

        Console.WriteLine();
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();

        Console.WriteLine(_prompts[_random.Next(_prompts.Count)]);

        Console.WriteLine();
        Console.WriteLine("You may begin thinking about the prompt...");
        ShowCountdown(5);

        Console.WriteLine();
        Console.WriteLine("Start listing your items.");
        Console.WriteLine("Press Enter after each item.");

        Stopwatch timer = Stopwatch.StartNew();

        string currentItem = "";

        while (timer.Elapsed.TotalSeconds < Duration)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    if (!string.IsNullOrWhiteSpace(currentItem))
                    {
                        _items.Add(currentItem.Trim());
                        currentItem = "";
                    }

                    Console.WriteLine();
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (currentItem.Length > 0)
                    {
                        currentItem = currentItem.Substring(0, currentItem.Length - 1);
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    currentItem += key.KeyChar;
                    Console.Write(key.KeyChar);
                }
            }
            else
            {
                Thread.Sleep(50);
            }
        }

        if (!string.IsNullOrWhiteSpace(currentItem))
        {
            _items.Add(currentItem.Trim());
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine($"You listed {_items.Count} items!");

        foreach (string item in _items)
        {
            Console.WriteLine("- " + item);
        }

        EndActivity();
    }
}