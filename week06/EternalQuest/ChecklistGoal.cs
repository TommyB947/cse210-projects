using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;



    public ChecklistGoal(string name, string description, int points, int target, int bonus) : base(name, description, points)
    {
        _amountCompleted = 0;
        _target = target;
        _bonus = bonus;
    }

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int complete) : base(name, description, points)
    {
        _amountCompleted = complete;
        _target = target;
        _bonus = bonus;
    }



    public override int RecordEvent()
    {
        int sum = 0;
        if (!IsComplete())
        {
            sum += _points;
            _amountCompleted += 1;
            if (IsComplete())
            {
                sum += _bonus;
            }
        }
        return sum;
    }

    public override bool IsComplete()
    {
        if (_amountCompleted == _target)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public override string GetDetailsString()
    {
        string output;
        if (IsComplete())
        {
            output = $"[X] {_shortName} ({_description}) -- Currently Completed: {_amountCompleted}/{_target} ";
        }
        else
        {
            output = $"[ ] {_shortName} ({_description}) -- Currently Completed: {_amountCompleted}/{_target} ";
        }
        return output;
    }

    public override string GetStringRepresentation()
    {
        string output = $"ChecklistGoal,{_shortName},{_description},{_points},{_bonus},{_target},{_amountCompleted}";
        return output;
    }
}