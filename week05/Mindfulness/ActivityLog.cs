using System;
using System.IO;

public class ActivityLog
{
    private string _fileName = "mindfulness_log.txt";

    public void SaveActivity(string activity, int duration)
    {
        using (StreamWriter writer = new StreamWriter(_fileName, true))
        {
            writer.WriteLine(
                $"{DateTime.Now} - {activity} - {duration} seconds"
            );
        }

        Console.WriteLine("Activity saved successfully!");
    }

    public void LoadLog()
    {
        if (File.Exists(_fileName))
        {
            Console.WriteLine("\n===== ACTIVITY HISTORY =====");

            string[] lines = File.ReadAllLines(_fileName);

            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
        }
        else
        {
            Console.WriteLine("No activity history found.");
        }
    }
}