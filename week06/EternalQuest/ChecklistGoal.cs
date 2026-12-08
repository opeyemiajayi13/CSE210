public class ChecklistGoal : Goal
{
    private int _targetCount;
    private int _completedCount;
    private int _bonus;

    public ChecklistGoal(
        string name,
        string description,
        int points,
        int targetCount,
        int bonus)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _completedCount = 0;
        _bonus = bonus;
    }

    public override int RecordEvent()
    {
        if (_completedCount >= _targetCount)
        {
            return 0;
        }

        _completedCount++;

        int earnedPoints = GetPoints();

        if (_completedCount == _targetCount)
        {
            earnedPoints += _bonus;
        }

        return earnedPoints;
    }

    public override bool IsComplete()
    {
        return _completedCount >= _targetCount;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "X" : " ";
        return $"[{status}] {GetName()} - Completed {_completedCount}/{_targetCount} times";
    }

    public override string GetStringRepresentation()
    {
        return $"Checklist|{base.GetStringRepresentation()}|{_targetCount}|{_completedCount}|{_bonus}";
    }

    public void SetProgress(int completedCount)
    {
        _completedCount = completedCount;
    }
}