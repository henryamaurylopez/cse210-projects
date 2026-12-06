using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();

        Console.WriteLine("Menu Options:");
        Console.WriteLine("1. Start Breathing Activity");
        Console.WriteLine("2. Start Reflecting Activity");
        Console.WriteLine("3. Start Listing Activity");
        Console.WriteLine("4. Quit");
        Console.Write("Select a choice from the menu: ");
        string choice = Console.ReadLine();

        while (choice != "4")
        {
            if (choice == "1")
            {
                BreathingActivity breathingActivity = new BreathingActivity();
                Console.Clear();
                breathingActivity.Run();
                Console.Clear();
                Main(args);
            }
            else if (choice == "2")
            {
                ReflectingActivity reflectingActivity = new ReflectingActivity();
                Console.Clear();
                reflectingActivity.Run();
                Console.Clear();
                Main(args);
            }
            else if (choice == "3")
            {
                ListingActivity listingActivity = new ListingActivity();
                Console.Clear();
                listingActivity.Run();
                Console.Clear();
                Main(args);
            }
            else if (choice == "4")
            {
                Console.WriteLine("Thank you for using the Mindfulness Program. Goodbye!");
                break;
            }
            else
            {
                Console.WriteLine("Invalid choice. Please select a valid option.");
                Thread.Sleep(2000);
                Main(args);
            }
            else
            {
                Console.WriteLine("Invalid choice. Please select a valid option.");
                Thread.Sleep(2000);
                Main(args);
            }
        }
    }
}