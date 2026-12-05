using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml;
using System.IO;
using System.IO.Enumeration;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using System.Runtime.Serialization;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score;



    public GoalManager()
    {
        _score = 0;
    }



    public void Start()
    {
        string input = "0";
        while (input != "6")
        {
            DisplayPlayerInfo();
            Console.WriteLine("");
            Console.WriteLine("Menu Options: ");
            Console.WriteLine(" 1. Create New Goal");
            Console.WriteLine(" 2. List Goals");
            Console.WriteLine(" 3. Save Goals");
            Console.WriteLine(" 4. Load Goals");
            Console.WriteLine(" 5. Record Goals");
            Console.WriteLine(" 6. Quit");
            Console.Write("Select a choice drom the menu: ");
            input = Console.ReadLine();
            
            if (input == "1")
            {
                CreateGoal();
            }

            if (input == "2")
            {
                ListGoalDetails();
            }

            if (input == "3")
            {
                SaveGoals();
            }

            if (input == "4")
            {
                LoadGoals();
            }

            if (input == "5")
            {
                RecordEvent();
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
    }
    
    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count(); i++)
        {
            Console.Write($"{i + 1}. ");
            string line = _goals[i].GetStringRepresentation();
            string[] parts = line.Split(",");
            Console.Write($"{parts[1]}");
            Console.WriteLine("");
        }
    }

    public void ListGoalDetails()
    {
        Console.Clear();
        Console.WriteLine("The goals are: ");
        for (int i = 0; i < _goals.Count(); i++)
        {
            Console.WriteLine(_goals[i].GetDetailsString());
        }
        Console.WriteLine("");
    }

    public void CreateGoal()
    {
        Console.Clear();
        Console.WriteLine("The types of Goals are: ");
        Console.WriteLine(" 1. Simple Goal");
        Console.WriteLine(" 2. Eternal Goal");
        Console.WriteLine(" 3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string input = Console.ReadLine();
        if (input == "1")
        {
            Console.Write("What is the name of the Goal? ");
            string name = Console.ReadLine();
            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();
            Console.Write("What is the amount of points associated with this goal? ");
            int points = int.Parse(Console.ReadLine());
            SimpleGoal simpleGoal = new SimpleGoal(name, description, points);
            _goals.Add(simpleGoal);
            Console.Clear();
        }

        if (input == "2")
        {
            Console.Write("What is the name of the Goal? ");
            string name = Console.ReadLine();
            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();
            Console.Write("What is the amount of points associated with this goal? ");
            int points = int.Parse(Console.ReadLine());
            EternalGoal eternalGoal = new EternalGoal(name, description, points);
            _goals.Add(eternalGoal);
            Console.Clear();
        }

        if (input == "3")
        {
            Console.Write("What is the name of your goal? ");
            string name = Console.ReadLine();
            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();
            Console.Write("What is the amount of points associated with this goal? ");
            int points = int.Parse(Console.ReadLine());
            Console.Write("How many times does this goal need to be accomplished? ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());
            ChecklistGoal checklistGoal = new ChecklistGoal(name, description, points, target, bonus);
            _goals.Add(checklistGoal);
            Console.Clear();
        }
    }

    public void RecordEvent()
    {
        Console.WriteLine("The goals are: ");
        ListGoalNames();
        Console.Write("What goal did you accomplish? ");
        string input = Console.ReadLine();
        int q = int.Parse(input);
        int points = _goals[q - 1].RecordEvent();
        Console.WriteLine($"Congratulations! You have earned {points} points. ");
        _score += points;
    }

    public void SaveGoals()
    {
        Console.Clear();
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();
        if (File.Exists(filename))
        {
            File.WriteAllText(filename, string.Empty);
        }
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            for (int i = 0; i < _goals.Count(); i++)
            {
            outputFile.WriteLine(_goals[i].GetStringRepresentation());
            }
        }
    }

    public void LoadGoals()
    {
        Console.Clear();
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();
        string[] lines = System.IO.File.ReadAllLines(filename);

        foreach (string line in lines)
        {
            string[] parts = line.Split(",");

            if (parts[0] == "SimpleGoal")
            {
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);
                bool complete = bool.Parse(parts[4]);
                SimpleGoal simpleGoal = new SimpleGoal(name, description, points, complete);
                _goals.Add(simpleGoal);
            }

            if (parts[0] == "EternalGoal")
            {
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);
                EternalGoal eternalGoal = new EternalGoal(name, description, points);
                _goals.Add(eternalGoal);
            }

            if (parts[0] == "ChecklistGoal")
            {
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);
                int bonus = int.Parse(parts[4]);
                int target = int.Parse(parts[5]);
                int amountCompleted = int.Parse(parts[6]);
                ChecklistGoal checklistGoal = new ChecklistGoal(name, description, points, target, bonus, amountCompleted);
                _goals.Add(checklistGoal);
            }

            if (int.TryParse(parts[0], out int result))
            {
                _score = int.Parse(parts[0]);
            }
        }
    }
}