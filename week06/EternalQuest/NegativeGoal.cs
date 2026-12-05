using System;

public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, string points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        // Returns negative points to deduct from total score
        return -Math.Abs(GetPoints());
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {_shortName} ({_description}) [Penalty: -{GetPoints()} pts]";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{_shortName},{_description},{_points}";
    }
}
