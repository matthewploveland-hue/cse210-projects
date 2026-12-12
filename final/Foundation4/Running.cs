using System.Data.Common;

class Running : Activity
{
    private decimal _distance = 0;
    public Running(decimal minutes, string date, decimal distance, string type) : base(minutes, date, type)
    {
        _distance = distance;
    }
    public override decimal GetSpeed()
    {
       return (_distance / _minutes) * 60;
    }
    
    public override decimal GetPace()
    {
        return _minutes / _distance;
    }
    
    public override decimal GetDistance()
    {
        return _distance;
    }
}