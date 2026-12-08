using System;

class Running : Activity
{
    private int _distance;



    public Running(string date, int duration, int distance) : base(date, duration, "Running")
    {
        _distance = distance;
    }
    
    public override double GetDistance()
    {
        return _distance;
    }

    public override double GetSpeed()
    {
        double speed = (_distance / _duration) * 60;
        return speed;
    }

    public override double GetPace()
    {
        double pace = _duration / _distance;
        return pace;
    }
}