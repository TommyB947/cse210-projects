using System;
using System.Runtime.CompilerServices;

public class SimpleGoal : Goal
{
    private bool _isComplete;
    


    public SimpleGoal(string name, string description, int points) : base(name, description, points)
    {
        _isComplete = false;
    }

    public SimpleGoal(string name, string description, int points, bool complete) : base(name, description, points)
    {
        _isComplete = complete;
    }



    public override int RecordEvent()
    {
        int sum = 0;
        if (!IsComplete())
        {
            sum += _points;
        }
        _isComplete = true;
        return sum;
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }

    public override string GetStringRepresentation()
    {
        string output = $"SimpleGoal,{_shortName},{_description},{_points},{_isComplete}";
        return output;
    }
}