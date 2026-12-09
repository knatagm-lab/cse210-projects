public class ChecklistGoal : Goal
{
    private int _targetCount;
    private int _currentCount;

    private int _bonus;

    public ChecklistGoal(string shortName, string description, int points, int targetCount, int bonus) : base(shortName, description, points)
    {
        _targetCount = targetCount;
        _currentCount = 0;
        _bonus = bonus;
    }

    public override int RecordEvent()
    {
        if (_currentCount < _targetCount)
        {
            _currentCount++;

            if (_currentCount == _targetCount)
            {
                return Points() + _bonus;
            }

            return Points();
        }

        return 0;
    }

    public override bool IsComplete()
    {
        return _currentCount >= _targetCount;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{status} {ShortName()} ({Description()}) -- Currently completed: {_currentCount}/{_targetCount}";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{ShortName()}|{Description()}|{Points()}|{_targetCount}|{_currentCount}|{_bonus}";
    }
}