using System;

class Program
{
    static void Main(string[] args)
    {
        string choice = "";

        while (choice != "4")
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Start Breathing Activity");
            Console.WriteLine("2. Start Reflecting Activity");
            Console.WriteLine("3. Start Listing Activity");
            Console.WriteLine("4. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity breathingActivity = new BreathingActivity();
                Console.Clear();
                breathingActivity.Run();
                Console.Clear();
            }
            else if (choice == "2")
            {
                ReflectingActivity reflectingActivity = new ReflectingActivity();
                Console.Clear();
                reflectingActivity.Run();
                Console.Clear();
            }
            else if (choice == "3")
            {
                ListingActivity listingActivity = new ListingActivity();
                Console.Clear();
                listingActivity.Run();
                Console.Clear();
            }
            else if (choice == "4")
            {
                Console.WriteLine("Thank you for using the Mindfulness Program. Goodbye!");
                Console.WriteLine("");
                Thread.Sleep(2000);
            }
            else
            {
                Console.WriteLine("Invalid choice. Please select a valid option.");
                Thread.Sleep(2000);
                Console.Clear();
            }
        }
    }
}