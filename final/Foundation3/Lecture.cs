class Lecture : Event{
    private string _speakerName = "";
    private int _capacity = 0;

    public Lecture(string title, string description, string date, string time, Address address, string speakerName, int capacity) : base( title, description, date, time, address)
    {
        _speakerName = speakerName;
        _capacity = capacity;
    }
    public override string DisplayFullDetails()
    {
        return $"Lecture: {_title}\n{_description}\nSpeaker: {_speakerName}\n{_date}   {_time}\n{_address.DisplayAddress()}\nCapacity: {_capacity}";
    }

    public override string DisplaySimpleDetails()
    {
        return $"Lecture: {_title}\n{_date}";
    }

}