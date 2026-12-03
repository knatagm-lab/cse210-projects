using System;

public class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathing", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {

    }

    public void Run()
    {
        StartingMessage();

        int elapsedTime = 0;

        while (elapsedTime < GetDuration())
        {
            int remainingTime = GetDuration() - elapsedTime;

            int breatheInTime = Math.Min(5, remainingTime);
            int breatheOutTime = Math.Min(5, remainingTime - breatheInTime);

            Console.WriteLine("Breathe in...");
            ShowCountDown(breatheInTime);

            if (breatheOutTime > 0)

            {
                Console.WriteLine("Now breathe out...");
                ShowCountDown(breatheOutTime);
            }

            elapsedTime += breatheInTime + breatheOutTime;
        }

        EndingMessage();
    }
}