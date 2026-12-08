using System;

class Swimming : Activity
{
    private int _laps;



    public Swimming(string date, int duration, int laps) : base(date, duration, "Swimming")
    {
        _laps = laps;
    }



    public override double GetDistance()
    {
        double distance = _laps * 50 / 1000;
        return distance;
    }

    public override double GetSpeed()
    {
        double distance = _laps * 50 / 1000;
        double speed = (distance / _duration) * 60;
        return speed;
    }

    public override double GetPace()
    {
        double distance = _laps * 50 / 1000;
        return _duration / distance;
    }
}