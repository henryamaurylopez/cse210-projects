using System;

public class Video
{
    private string _title;
    private string _author;
    private double _videoLength;
    private List<Comment> _comments = new List<Comment>();

    public Video()
    {
        _title = "";
        _author = "Unknown";
        _videoLength = 0.00;
    }

    public Video(string title)
    {
        _title = title;
        _author = "Unknown";
        _videoLength = 0.00;
    }

    public Video(string title, string author)
    {
        _title = title;
        _author = author;
        _videoLength = 0.00;
    }

    public Video(string title, string author, double duration)
    {
        _title = title;
        _author = author;
        _videoLength = duration;
    }


    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    private int TotalComments()
    {
        return _comments.Count();
    }

    public void ShowVideoInfo()
    {
        Console.WriteLine($"Title: {_title}");
        Console.WriteLine($"Length in seconds: {_videoLength}");
        Console.WriteLine($"Author: {_author}");
        Console.WriteLine($"Number of comments: {TotalComments()}");
        Console.WriteLine("");
        Console.WriteLine("Comments:");
        foreach (Comment comment in _comments)
        {
            comment.ShowComment();
        }
    }
}