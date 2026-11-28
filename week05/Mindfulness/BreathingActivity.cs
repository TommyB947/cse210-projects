using System;
using System.Data;

class BreathingActivity : Activity
{
    public BreathingActivity(string name, string description) : base(name, description)
    {
        
    }



    public void Run()
    {
        int seconds = 8;
        DisplayStartingMessage();
        int count = _duration / seconds;
        int remainder = _duration % seconds;
        int direction = 0;
        while (count != 0)
        {
            if (count % 2 == 0)
            {
                Console.WriteLine("");
                Console.WriteLine("");
                Console.Write("Breathe in... ");
                direction = 1;
            }
            if (count % 2 != 0)
            {
                Console.WriteLine("");
                Console.Write("Breathe out... ");
                direction = 0;
            }
            ShowCountDown(seconds);
            count -= 1;
        }
        if (remainder != 0)
        {
            if (direction == 0)
            {
                Console.WriteLine("");
                Console.WriteLine("");
                Console.Write("Breathe in... ");
                ShowCountDown(remainder);
                remainder = 0;
            }
            else
            {
                Console.WriteLine("");
                Console.Write("Breathe out... ");
                ShowCountDown(remainder);
                remainder = 0;
            }
        }
        
        DisplayEndingMessage();
        Console.Clear();
    }
}