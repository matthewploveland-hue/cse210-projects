class Cycling : Activity
{
    private decimal _speed = 0;
    public Cycling(decimal minutes, string date, decimal speed, string type) : base(minutes, date, type)
    {
        _speed = speed;
    }
    public override decimal GetSpeed()
    {
        return _speed;
    }
    
    public override decimal GetPace()
    {
        return (_minutes / (_speed * (_minutes / 60)));
    }
    public override decimal GetDistance()
    {
        return _speed * (_minutes / 60);
    }
}