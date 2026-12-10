using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running running = new Running(DateTime.Now, 30, 5.0);
        activities.Add(running);

        Cycling cycling = new Cycling(DateTime.Now, 60, 20.0);
        activities.Add(cycling);

        Swimming swimming = new Swimming(DateTime.Now, 45, 30);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}