using System;
using System.Dynamic;
using System.Runtime.CompilerServices;

abstract class Activity
{
    private string _date;
    protected double _duration;
    private string _activity;



    public Activity(string date, int duration, string activity)
    {
        _date = date;
        _duration = duration;
        _activity = activity;
    }



    public abstract double GetDistance();
    
    public abstract double GetSpeed();

    public abstract double GetPace();

    public virtual string GetSummary()
    {
        double distance =  GetDistance();
        double speed = GetSpeed();
        double pace = GetPace();
        string summary = $"{_date} ({_activity}) - Distance {distance} km, Speed {speed} kph, Pace {pace} min per km";
        return summary;
    }
}