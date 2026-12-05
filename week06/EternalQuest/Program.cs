/*
 * Creativity:
 * 1. Added GoalManager.DisplayPlayerInfo() to determine a user's level 
 *    Increment level by 1 per 500 points and assign a rank title.
 * 2. Added NegativeGoal Class to track bad habits.
 *    Recording a NegativeGoal deducts points from the user's total score.
 */

using System;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello World! This is the EternalQuest Project.");
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}