using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        activities.Add(new Running(new DateTime(2026, 12, 11), 30, 5));
        activities.Add(new Cycling(new DateTime(2026, 12, 12), 45, 20));
        activities.Add(new Swimming(new DateTime(2026, 12, 13), 60, 20));

        Console.WriteLine("---------------------------------------------------------------------------------------------");
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
        Console.WriteLine("---------------------------------------------------------------------------------------------");
        Console.WriteLine("");
    }
}