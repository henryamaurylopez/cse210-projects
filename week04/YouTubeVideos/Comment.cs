using System;

public class Comment
{
    private string _profileName;
    private string _commentText;

    public Comment(string name, string comment)
    {
        _profileName = name;
        _commentText = comment;
    }


    public void ShowComment()
    {
        Console.WriteLine($"{_profileName}:");
        Console.WriteLine(_commentText);
        Console.WriteLine("");
    }
}
