/* I added an additional feature to this program that allows the user to enter 
the number of words that they want to hide each time that they click on 'Enter'.*/

using System;
using System.ComponentModel.DataAnnotations;

class Program
{
    static void Main(string[] args)
    {
        Reference reference = new Reference("Juan", 3, 16);
        Scripture scripture = new Scripture
        (
            reference,
            "Porque de tal manera amo Dios al mundo que ha dado a Su Hijo Unigenito para que todo aquel que en El cree no se pierda mas tenga vida eterna."
        );
        int wordsToHide;

        Console.WriteLine(scripture.GetDisplayText());
        Console.WriteLine("");
        Console.Write("How many words do you want to delete each time? ");
        string input01 = Console.ReadLine();
        while (!int.TryParse(input01, out wordsToHide))
        {
            Console.WriteLine("Invalid entry. Please enter a number.");
            Console.WriteLine("");
            Console.Write("How many words do you want to delete each time? ");
            input01 = Console.ReadLine();
        }
        wordsToHide = int.Parse(input01);

        Console.Clear();

        while (scripture.IsCompletelyHidden() == false)
        {
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine("");
            Console.Write("Click 'Enter' to hide some words from the scripture or type 'quit' to end the program. ");
            string input02 = Console.ReadLine();
            if (input02 == "quit")
            {
                break;
            }
            Console.Clear();
            scripture.HideRandomWords(wordsToHide);
        }
    }
}
