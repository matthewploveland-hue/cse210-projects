abstract class Activity {
    protected decimal _minutes = 0;
    protected string _date = "";
    protected string _type = "";
    public Activity(decimal minutes, string date, string type)
    {
        _minutes = minutes;
        _date = date;
        _type = type;
    }
    public abstract decimal GetSpeed();
    
    public abstract decimal GetPace();
    
    public abstract decimal GetDistance();
    
    public string GetSummary()
    {
        return $"{_date} {_type} ({_minutes} minutes)- Distance: {GetDistance():F2} miles, Speed: {GetSpeed():F2} mph, Pace: {GetPace():F2} min per mile";
    }

}