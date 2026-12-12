abstract class Event {
    protected string _title = "";
    protected string _description = "";
    protected string _date = "";
    protected string _time = "";
    protected Address _address;
    public Event(string title, string description, string date, string time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }
    public string DisplayStandardDetails()
    //Lists the title, description, date, time, and address
    {
        return $"{_title}\n{_description}\n{_date}   {_time}\n{_address.DisplayAddress()}";
    }
    public abstract string DisplayFullDetails();
    //Lists all of the above, plus type of event and information specific to that event type
    public abstract string DisplaySimpleDetails();
    //Lists the type of event, title, and the date

    
}