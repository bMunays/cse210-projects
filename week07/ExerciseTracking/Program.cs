using System;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello World! This is the ExerciseTracking Project.");

        List<Activity> activities = new List<Activity>();

        Running run = new Running("03 Dec 2026", 30, 3.0);
        Cycling cycle = new Cycling("04 Dec 2026", 45, 12.0);
        Swimming swim = new Swimming("05 Dec 2026", 40, 20);

        activities.Add(run);
        activities.Add(cycle);
        activities.Add(swim);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}