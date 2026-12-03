using System;
using System.Threading;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public string GetName()
    {
        return _name;
    }
    public string GetDescription()
    {
        return _description;
    }
    public int GetDuration()
    {
        return _duration;
    }

    public void StartingMessage()
    {
        Console.WriteLine($"Welcome to the {GetName()}.");
        Console.WriteLine();
        Console.WriteLine(GetDescription());
        Console.WriteLine();
        Console.WriteLine($"How long, in seconds, would you like for your session? ");

        _duration = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Get ready...");
        Thread.Sleep(3000);
    }

    public void ShowSpinner(int seconds)
    {
        int counter = 0;
        int duration = seconds * 1000;
        string[] symbols = {"|", "/", "-", "\\"};

        while (counter < duration)
        {
            foreach (string symbol in symbols)
            {
                Console.Write(symbol);
                Thread.Sleep(500);
                Console.Write("\b \b");            
            }

            counter += 2000;
        }
    } 

    public void ShowCountDown(int seconds)
    {
        while (seconds > 0)
        {
            Console.Write(seconds);
            Thread.Sleep(1000);
            Console.Write("\b \b");  
            seconds--;
        }  
    }

    public void EndingMessage()
    {
        Console.WriteLine("Well done!");
        Console.WriteLine($"You have completed another {GetDuration()} seconds of the {GetName()}.");
        ShowSpinner(3);
    }
}