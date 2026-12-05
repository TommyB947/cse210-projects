using System;

//I didn not use AI to complete this project. 
//My main additions to the program were to reformat some of the smaller pieces of it. 
//I changed the appearance of the UI to perform more concole clears. 
//I also added functionality so once a goal is compledted it can't be recompleted (unless its an eternal goal of course... those can't be compledted)
//Finally I made the points section an int instead of a string (One thing I looed at said it should be an int but the class diagram said it should be a string... I made it a int)
class Program
{
    static void Main(string[] args)
    {
        GoalManager goalManager1 = new GoalManager();
        goalManager1.Start();
    }
}