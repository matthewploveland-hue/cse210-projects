using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Reflection.PortableExecutable;
class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();
        Cycling cycling = new Cycling(34, "April 20, 2022", 23.5m, "Cycling");
        activities.Add(cycling);
        Running running = new Running(43, "May 12, 2023", 3.4m, "Running");
        activities.Add(running);
        Swimming swimming = new Swimming(38, "October 12, 2025", 40, "Swimming");
        activities.Add(swimming);
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}