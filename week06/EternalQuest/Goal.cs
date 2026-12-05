using System;
using System.Xml;

public abstract class Goal
{
    public string _shortName;
    protected string _description;
    protected int _points;



    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }



    public abstract int RecordEvent();

    public abstract bool IsComplete();

    public virtual string GetDetailsString()
    {
        string output;
        if (IsComplete())
        {
            output = $"[X] {_shortName} ({_description})";
        }
        else
        {
            output = $"[ ] {_shortName} ({_description})";
        }
        return output;
    }

    public abstract string GetStringRepresentation();
}