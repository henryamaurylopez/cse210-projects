using System;

public abstract class Activity
{
    private string _activityType;
    private DateTime _date;
    private double _duration;

    public Activity(string activityType, DateTime date, double minutes)
    {
        _activityType = activityType;
        _date = date;
        _duration = minutes;
    }

    public double GetDuration()
    {
        return _duration;
    }

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    public string GetSummary()
    {
        return $"{_date.ToString("dd MMM yyyy")} {_activityType} ({_duration} min)- Distance {GetDistance():F1} km, Speed: {GetSpeed():F1} kph, Pace: {GetPace():F1} min per km";
    }
}