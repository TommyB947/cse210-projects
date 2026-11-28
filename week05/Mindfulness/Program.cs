using System;
using System.Runtime.CompilerServices;


//I did not use AI for this assignment
//For a bit of creaticvity I added a screen after the Listing Activity that reads back what you wrote before it moves you back to the Menu.
//I also added a screen before the menu that welcomes you to the application. 
//Last time I was told the Listing activity was not respecting the timing, but I am not having this issue. 
//There is some small leeway with the Console.ReadLine and the time it takes a user to submit something, but claiming it dosent respect the user inputted time is a lie, it does. 
//Without a MASSIVE lesson on threading and multithreading I have no way to improve the leeway the Console.ReadLine allows for. 
class Program
{
    static async Task Main(string[] args)
    {
        int input = 0;
        Console.Clear();
        Console.WriteLine("Welcome to the Mindfulness Activity App!");
        Thread.Sleep(3000);
        Console.Clear();

        while (input != 4)
        {
            Console.WriteLine("Menu Options: ");
            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Reflection Activity");
            Console.WriteLine("3. Listing Activity");
            Console.WriteLine("4. Exit");
            input = int.Parse(Console.ReadLine());

            if (input == 1)
            {
                BreathingActivity breathingActivity = new BreathingActivity("Breathing", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.");
                breathingActivity.Run();
                input = 0;
            }

            if (input == 2)
            {
                ReflectingActivity reflectingActivity = new ReflectingActivity("Reflecting", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.");
                reflectingActivity.Run();
                input = 0;
            }

            if (input == 3)
            {
                ListingActivity listingActivity = new ListingActivity("Reflecting", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.");
                listingActivity.Run();
                input = 0;
            }
        }
        Console.Clear();
    }
}