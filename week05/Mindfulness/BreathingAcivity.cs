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

        int time = _duration;

        Console.Clear();

        Console.WriteLine("Get ready...");
        ShowSpinner(3);
        
        Console.WriteLine("");

        while (time > 0)
        {
            Console.WriteLine("Breath in...");
            ShowCountDown(4);

            Console.WriteLine("Now breath out...");
            ShowCountDown(4);

            Console.WriteLine("");

            time -= 8;
        }

        DisplayEndingMessage();
    }
}