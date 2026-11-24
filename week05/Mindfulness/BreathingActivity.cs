using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing",
            "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing."
          )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(Duration);
        bool breatheIn = true;

        while (DateTime.Now < endTime)
        {
            if (breatheIn)
            {
                Console.Write("Breathe in...");
                ShowCountDown(4);
                Console.WriteLine();
            }
            else
            {
                Console.Write("Now breathe out...");
                ShowCountDown(6);
                Console.WriteLine();
                Console.WriteLine();
            }

            breatheIn = !breatheIn;
        }

        DisplayEndingMessage();
    }
}