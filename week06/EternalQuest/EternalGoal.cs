using System;

public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points) : base(name, description, points)
    {
        
    }



    public override int RecordEvent()
    {
        int sum = 0;
        sum += _points;
        return sum;
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetStringRepresentation()
    {
        string output = $"EternalGoal,{_shortName},{_description},{_points}";
        return output;
    }
}