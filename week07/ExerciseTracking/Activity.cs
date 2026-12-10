public abstract class Activity
{
    private string _date;
    private int _length;

    public Activity(DateTime date, int length)
    {
        _date = date.ToString("dd MMM yyyy");
        _length = length;
    }

    public string GetDate()
    {
        return _date;
    }

    public int GetLength()
    {
        return _length;
    }

    public virtual string GetSummary()
    {
        return $"{GetDate()} {GetActivityName()} ({GetLength()} min) : Distance: {GetDistance():F1} km, Speed: {GetSpeed():F1} kph, Pace: {GetPace():F1} min per km";
    }

    public abstract string GetActivityName();

    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();
}