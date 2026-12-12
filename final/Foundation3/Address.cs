class Address {
    private string _streetAddress = "";
    private string _city = "";
    private string _state = "";
    private int _zipCode = 0;
    private string _country = "";
    public Address(string streetAddress, string city, string state, int zipCode, string country)
    {
        _streetAddress = streetAddress;
        _city = city;
        _state = state;
        _zipCode = zipCode;
        _country = country;
    }
    public string DisplayAddress()
    {
        return $"Address:\n{_streetAddress}\n{_city}, {_state} {_zipCode}\n{_country}";
    }    
}