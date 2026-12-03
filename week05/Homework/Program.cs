using System;

class Program
{
    static void Main(string[] args)
    {
        Assignment assignment = new Assignment("Henry", "Religion");
        Console.WriteLine(assignment.GetSummary());

        WritingAssignment writingAssignment = new WritingAssignment("Henry", "English", "The Verb To Be");
        Console.WriteLine(writingAssignment.GetSummary());
        Console.WriteLine(writingAssignment.GetWritingInformation());

        MathAssignment mathAssignment = new MathAssignment("Henry", "Multiplication", "4.3", "1-9");
        Console.WriteLine(mathAssignment.GetSummary());
        Console.WriteLine(mathAssignment.GetHomeworkList());
    }
}