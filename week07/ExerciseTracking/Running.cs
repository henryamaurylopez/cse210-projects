using System;

public class Running : Activity
{
    private double _distance;

    public Running(DateTime date, double minutes, double distance) : base("Running", date, minutes)
    {
        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }

    public override double GetSpeed()
    {
        return (_distance / GetDuration()) * 60;
    }

    public override double GetPace()
    {
        return GetDuration() / _duration;
    }
}