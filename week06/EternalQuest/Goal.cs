public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    protected string ShortName()
    {
        return _shortName;
    }
    protected string Description()
    {
        return _description;
    }
    protected int Points()
    {
        return _points;
    }

    public abstract int RecordEvent();
    public abstract bool IsComplete();
    public virtual string GetDetailsString()

    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{status} {ShortName()} ({Description()})";
    }

    public abstract string GetStringRepresentation();
}