using System;

public class NegativeGoal : Goal
{
    private int _timesOccurred;

    public NegativeGoal(string name, string description, int penaltyPoints, int timesOccurred = 0)
        : base(name, description, Math.Abs(penaltyPoints))
    {
        _timesOccurred = timesOccurred;
    }

    public override int RecordEvent()
    {
        _timesOccurred++;
        return -Points;
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {ShortName} ({Description}) -- Recorded {_timesOccurred} time(s) (-{Points} pts each)";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{ShortName},{Description},{Points},{_timesOccurred}";
    }
}