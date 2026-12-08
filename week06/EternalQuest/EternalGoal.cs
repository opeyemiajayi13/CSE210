public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        // Eternal goals can be recorded repeatedly.
        return GetPoints();
    }

    public override bool IsComplete()
    {
        // Eternal goals are never marked as complete.
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[ ] {GetName()} (Eternal Goal)";
    }

    public override string GetStringRepresentation()
    {
        return $"Eternal|{base.GetStringRepresentation()}";
    }
}