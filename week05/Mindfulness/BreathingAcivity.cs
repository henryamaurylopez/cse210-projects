using System;

public class BreathingActivity : Activity
{
    // Constructor
    public BreathingActivity()
    {
        _name = "Breathing Activity";
        _description = "This activity will help you relax by guiding you through slow breathing. Clear your mind and focus on your breathing.";
    }

    // Behaviors
    public void Run()
    {
        DisplayStartingMessage();

        Console.Clear();

        Console.WriteLine("Get ready...");
        ShowSpinner(3);

        while (_duration > 0)
        {
            Console.Write("Breath in...");
            ShowCountDown(4);

            Console.WriteLine("Now breath out...");
            ShowCountDown(4);

            Console.WriteLine("");

            _duration -= 8;
        }

        DisplayEndingMessage();
    }
}