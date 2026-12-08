using System;
using System.Diagnostics;

//I did not use AI to complete this assignment. 
//I made a guess to assume that the assignment wants me to put bicycle speed in terms of km per hour and not km per minute. 
//If this is incorrect and I am supposed to put speed in reference to km per minute see comment in Bicycle.cs for the other calculations. 

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();
        
        Running running1 = new Running("01/01/2004", 60, 10);
        activities.Add(running1);

        Bicycle bicycle1 = new Bicycle("01/03/2004", 45, 30);
        activities.Add(bicycle1);

        Swimming swimming1 = new Swimming("01/11/2004", 60, 20);
        activities.Add(swimming1);

        for (int i = 0; i < activities.Count(); i++)
        {
            Console.WriteLine(activities[i].GetSummary());
        }
    }
}