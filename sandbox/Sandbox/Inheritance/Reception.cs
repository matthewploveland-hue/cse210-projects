class Reception : Event {
    private string _emailRSVP = "";
    public Reception(string title, string description, string date, string time, Address address, string emailRSVP) : base( title, description, date, time, address)
    {
        _emailRSVP = emailRSVP;
    }
    public override string DisplayFullDetails()
    {
        return $"Reception: {_title}\n{_description}\n{_date}   {_time}\n{_address.DisplayAddress()}\nSend us an email to RSVP! {_emailRSVP}";
    }

    public override string DisplaySimpleDetails()
    {
        return $"Reception: {_title}\n{_date}";
    }

}