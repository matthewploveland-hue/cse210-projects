class Swimming : Activity
{
    private decimal _laps = 0;
    public Swimming(decimal minutes, string date, decimal laps, string type) : base(minutes, date, type)
    {
        _laps = laps;
    }
    public override decimal GetSpeed()
    {
        return ((((_laps * 50) / 1000) * 0.62m) / _minutes) * 60;
    }
    
    public override decimal GetPace()
    {
        return _minutes / (((_laps * 50) / 1000) * 0.62m);
    }
    
    public override decimal GetDistance()
    {
        return (((_laps * 50) / 1000) * 0.62m);
    }

}