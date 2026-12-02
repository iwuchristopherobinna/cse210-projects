using System;
using System.Collections.Generic;
using System.IO;

/*
 * Creativity / Exceeding Requirements:
 * 1. Level & Rank System: Converts the user's score into a quest level and title (e.g., Initiate, Wayfarer, Seeker, Guardian, Quest Champion) and displays progress to the next level.
 * 2. Negative Goals: Added a NegativeGoal derived class that deducts points when an unwanted habit is recorded, while keeping the score from dropping below 0.
 * 3. Safe Input & File Handling: Validates numeric choices/inputs and safely parses saved goal files.
 */

class Program
{
    private static List<Goal> _goals = new List<Goal>();
    private static int _score = 0;

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Please select a valid option (1-6).");
                    break;
            }
        }
    }

    private static void DisplayPlayerInfo()
    {
        int level = (_score / 1000) + 1;
        string rank = GetRankForLevel(level);
        int pointsIntoLevel = _score % 1000;
        int pointsToNext = 1000 - pointsIntoLevel;

        Console.WriteLine($"You have {_score} points. | Level {level} ({rank}) — {pointsToNext} pts to Level {level + 1}");
    }

    private static string GetRankForLevel(int level)
    {
        if (level >= 10) return "Eternal Champion";
        if (level >= 7) return "Quest Master";
        if (level >= 4) return "Steadfast Seeker";
        if (level >= 2) return "Wayfarer";
        return "Initiate";
    }

    private static void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (Habit to avoid)");
        Console.Write("Which type of goal would you like to create? ");
        string typeChoice = Console.ReadLine();

        if (typeChoice != "1" && typeChoice != "2" && typeChoice != "3" && typeChoice != "4")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        int points = ReadPositiveInt(
            typeChoice == "4"
                ? "How many points should be deducted each time this happens? "
                : "What is the amount of points associated with this goal? "
        );

        if (typeChoice == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (typeChoice == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (typeChoice == "3")
        {
            int target = ReadPositiveInt("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadPositiveInt("What is the bonus for accomplishing it that many times? ");
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else if (typeChoice == "4")
        {
            _goals.Add(new NegativeGoal(name, description, points));
        }

        Console.WriteLine("Goal created!");
    }

    private static void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created or loaded yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private static void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available to record.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].ShortName}");
        }

        Console.Write("Which goal did you accomplish? ");
        if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        Goal selectedGoal = _goals[index - 1];
        int delta = selectedGoal.RecordEvent();

        if (delta > 0)
        {
            _score += delta;
            Console.WriteLine($"Congratulations! You have earned {delta} points!");
            Console.WriteLine($"You now have {_score} points.");
        }
        else if (delta < 0)
        {
            _score = Math.Max(0, _score + delta);
            Console.WriteLine($"Recorded. {Math.Abs(delta)} points deducted.");
            Console.WriteLine($"You now have {_score} points.");
        }
    }

    private static void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Filename cannot be empty.");
            return;
        }

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Goals saved to {filename}.");
    }

    private static void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(filename) || !File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0 || !int.TryParse(lines[0], out int loadedScore))
        {
            Console.WriteLine("File format is invalid.");
            return;
        }

        List<Goal> loadedGoals = new List<Goal>();

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line) || !line.Contains(":"))
            {
                continue;
            }

            int colonIndex = line.IndexOf(':');
            string goalType = line.Substring(0, colonIndex);
            string[] parts = line.Substring(colonIndex + 1).Split(',');

            if (goalType == "SimpleGoal" && parts.Length >= 4)
            {
                loadedGoals.Add(new SimpleGoal(
                    parts[0],
                    parts[1],
                    int.Parse(parts[2]),
                    bool.Parse(parts[3])
                ));
            }
            else if (goalType == "EternalGoal" && parts.Length >= 3)
            {
                loadedGoals.Add(new EternalGoal(
                    parts[0],
                    parts[1],
                    int.Parse(parts[2])
                ));
            }
            else if (goalType == "ChecklistGoal" && parts.Length >= 6)
            {
                loadedGoals.Add(new ChecklistGoal(
                    parts[0],
                    parts[1],
                    int.Parse(parts[2]),
                    int.Parse(parts[3]),
                    int.Parse(parts[4]),
                    int.Parse(parts[5])
                ));
            }
            else if (goalType == "NegativeGoal" && parts.Length >= 4)
            {
                loadedGoals.Add(new NegativeGoal(
                    parts[0],
                    parts[1],
                    int.Parse(parts[2]),
                    int.Parse(parts[3])
                ));
            }
        }

        _score = loadedScore;
        _goals = loadedGoals;
        Console.WriteLine($"Goals loaded from {filename}.");
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
            {
                return value;
            }
            Console.WriteLine("Please enter a positive whole number.");
        }
    }
}