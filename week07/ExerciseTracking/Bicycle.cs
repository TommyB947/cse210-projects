using System;

class Bicycle : Activity
{
    private double _speed;



    public Bicycle(string date, int duration, int speed) : base(date, duration, "Bicycling")
    {
        _speed = speed;
    }



    public override double GetDistance()
    {
        double distance = (_speed / 60) * _duration;
        //double distance = _speed * _duration;
        return distance;
    }

    public override double GetSpeed()
    {
        double speed = _speed;
        //double speed = _speed / 60;
        return speed;
    }

    public override double GetPace()
    {
        double speed = _speed;
        //double speed = _speed / 60;
        return 60 / speed;
    }
}