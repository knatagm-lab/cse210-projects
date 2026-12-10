public class Swimming : Activity
{
    private int _laps;

    public Swimming(DateTime date, int length, int laps) : base(date, length)
    {
        _laps = laps;
    }

    public override string GetActivityName()
    {
        return "Swimming";
    }

    public override double GetDistance()
    {
        return _laps * 50 / 1000.0; // Assuming each lap is 50 meters
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetLength()) * 60; // Speed in km/h
    }

    public override double GetPace()
    {
        return (GetLength() / GetDistance()); // Pace in min/km
    }
}