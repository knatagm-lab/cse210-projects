using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _responses;
    public ListingActivity() : base("Listing", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _prompts = new List<string>();
        _responses = new List<string>();

        _prompts.Add("Who are people that you appreciate?");
        _prompts.Add("What are personal strengths of yours?");
        _prompts.Add("Who are people that you have helped this week?");
        _prompts.Add("When have you felt the Holy Ghost this month?");
        _prompts.Add("Who are some of your personal heroes?");
    }

    public string GetRandomPrompt()
    {
        Random random = new Random();
        int index = random.Next(_prompts.Count);
        return _prompts[index];
    }

    public void Run()
    {
        StartingMessage();
        _responses.Clear();

        string prompt = GetRandomPrompt();
        Console.WriteLine(prompt);

        Console.WriteLine("You may begin in: ");
        ShowCountDown(5);

        string response = "";

        DateTime startTime = DateTime.Now;

        while ((DateTime.Now - startTime).TotalSeconds < GetDuration())
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();

                    if (!string.IsNullOrWhiteSpace(response))
                    {
                        _responses.Add(response);
                        response = "";
                    }
                }
                else if (keyInfo.Key == ConsoleKey.Backspace)
                {
                    if (response.Length > 0)
                    {
                        response = response.Substring(0, response.Length - 1);
                        Console.Write("\b \b");
                    }
                }
                
                else if (!char.IsControl(keyInfo.KeyChar))
                {
                    response += keyInfo.KeyChar;
                    Console.Write(keyInfo.KeyChar);
                }
            }
        }

        Console.WriteLine();


        if (!string.IsNullOrWhiteSpace(response))
        {
            _responses.Add(response);
        }

        Console.WriteLine($"You listed {_responses.Count} items!");

        EndingMessage();
    }
}
