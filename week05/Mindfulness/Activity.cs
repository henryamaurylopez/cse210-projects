using System;
using System.Collections.Generic;
using System.Threading;

public class Activity
{
    // Attributes
    protected string _name;
    protected string _description;
    protected int _duration;

    // Constructor
    public Activity()
    {
        _name = "";
        _description = "";
        _duration = 0;
    }

    // Behaviors
    public void DisplayStartingMessage()
    {
        Console.WriteLine($"Welcome to the {_name} activity!");
        Console.WriteLine("");
        Console.WriteLine(_description);
        Console.WriteLine("");
        Console.Write("How long, in seconds, would you like for your session? ");
        string input = Console.ReadLine();

        if (!int.TryParse(input, out _duration))
        {
            Console.WriteLine("Please enter a valid number for the duration.");
            ShowSpinner(3);
            Console.Clear();
            DisplayStartingMessage();
        }
        else if (_duration <= 0)
        {
            Console.WriteLine("Please enter a positive number for the duration.");
            ShowSpinner(3);
            Console.Clear();
            DisplayStartingMessage();
        }
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine("Well done!");
        ShowSpinner(3);
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name} activity.");
        ShowSpinner(3);
    }

    public void ShowSpinner(int seconds)
    {
        List<string> spinnerStrings = new List<string> { "|", "/", "-", "\\" };
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(seconds);
        int i = 0;

        while (DateTime.Now < endTime)
        {
            string s = spinnerStrings[i];

            Console.Write(s);
            Thread.Sleep(250);
            Console.Write("\b \b");

            i++;

            if (i >= spinnerStrings.Count)
            {
                i = 0;
            }
        }
    }

    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
}