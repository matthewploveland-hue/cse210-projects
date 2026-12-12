class Customer {
    private string _name = "";
    private Address _address;
    
    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }
    public string GetCustomerName()
    {
        return _name;
    }
    public bool GetIsUSA()
    {
        return _address.IsInUSA();
    }
    public string GetAddressDisplay()
    {
        return _address.DisplayAddress();
    }
}