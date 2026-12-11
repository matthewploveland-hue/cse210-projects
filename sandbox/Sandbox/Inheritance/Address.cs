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
    public string GetCountry()
    {
        return _country;
        //maybe delete
    }
    public string DisplayAddress()
    {
        return $"Address:\n{_streetAddress}\n{_city}, {_state} {_zipCode}\n{_country}";
    }    
    // public bool IsInUSA()
    // {
    //     if (_country == "USA" || _country == "United States" || _country == "United States of America")
    //     {
    //         return false;
    //     }
    //     else
    //     {
    //         return true;
    //     }
    // }
}