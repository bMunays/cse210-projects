using System;
using System.ComponentModel.DataAnnotations;

public abstract class Activity
{
    private string _date;
    private int _length;

    // constructor
    public Activity(string date, int length)
    {
        _date = date;
        _length = length;
    }

    // Getters and Setters for date and length
    public string GetDate()
    {
        return _date;
    }
    public void SetDate(string date)
    {
        _date = date;
    }

    public int GetLength()
    {
        return _length;
    }

    public void SetLength(int length)
    {
        _length = length;
    }

    // 
    public virtual string GetSummary()
    {
        return $"{_date} {GetType().Name} ({_length} min)- Distance {GetDistance():0.0} miles, Speed {GetSpeed():0.0} mph, Pace: {GetPace():0.0} min per mile";
    }

    // abstract methods
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
}