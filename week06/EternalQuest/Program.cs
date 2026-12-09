using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Display Goals");
            Console.WriteLine("2. Record Event");
            Console.WriteLine("3. Display Score");
            Console.WriteLine("4. Create New Goal");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    manager.DisplayGoals();
                    break;

                case "2":
                    Console.Write("Enter the goal number to record an event: ");
                    if (int.TryParse(Console.ReadLine(), out int goalNumber))
                    {
                        int pointsEarned = manager.RecordEvent(goalNumber - 1);
                        if (pointsEarned > 0)
                        {
                            Console.WriteLine($"Event recorded! You earned {pointsEarned} points.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid goal number or goal already completed.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");
                    }
                    break;

                case "3":
                    Console.WriteLine($"Current Score: {manager.GetScore()}");
                    break;

                case "4":
                    Console.WriteLine("Select goal type:");
                    Console.WriteLine("1. Simple Goal");
                    Console.WriteLine("2. Eternal Goal");
                    Console.WriteLine("3. Checklist Goal");

                    Console.Write("Choose an option: ");
                    string goalType = Console.ReadLine();

                    Console.Write("Enter the goal name: ");
                    string goalName = Console.ReadLine();

                    Console.Write("Enter the goal description: ");
                    string goalDescription = Console.ReadLine();

                    Console.Write("Enter the points for the goal: ");
                    if (int.TryParse(Console.ReadLine(), out int points))
                    {
                        if (goalType == "1")
                        {
                            manager.AddGoal(new SimpleGoal(goalName, goalDescription, points));
                            Console.WriteLine("Goal added successfully.");
                        }
                        else if (goalType == "2")
                        {
                            manager.AddGoal(new EternalGoal(goalName, goalDescription, points));
                            Console.WriteLine("Goal added successfully.");
                        }
                        else if (goalType == "3")
                        {
                            Console.Write("Enter the target count for the checklist goal: ");
                            if (int.TryParse(Console.ReadLine(), out int targetCount))
                            {
                                Console.Write("Enter the bonus points for completing the checklist goal: ");
                                if (int.TryParse(Console.ReadLine(), out int bonus))
                                {
                                    manager.AddGoal(new ChecklistGoal(goalName, goalDescription, points, targetCount, bonus));
                                    Console.WriteLine("Goal added successfully.");
                                }
                                else
                                {
                                    Console.WriteLine("Invalid input for bonus points.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid input for target count.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid goal type selected.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input for points.");
                    }
                    break;

                case "5":
                    Console.Write("Enter the filename to save goals: ");
                    string saveFilename = Console.ReadLine();
                    manager.SaveGoals(saveFilename);
                    Console.WriteLine("Goals saved successfully.");
                    break;

                case "6":
                    Console.Write("Enter the filename to load goals: ");
                    string loadFilename = Console.ReadLine();

                    bool loaded = manager.LoadGoals(loadFilename);
                    if (loaded)
                    {
                        Console.WriteLine("Goals loaded successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Failed to load goals.");
                    }
                    break;

                case "7":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
}
