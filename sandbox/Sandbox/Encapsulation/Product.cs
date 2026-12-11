class Product
{
    private string _name = "";
    private int _productID = 0;
    private decimal _price = 0;
    private int _quantity = 0;

    public Product(string name, int product_id, decimal price, int quantity)
    {
        _name = name;
        _productID = product_id;
        _price = price;
        _quantity = quantity;
    }

    public string GetProductName()
    {
        return _name;
    }
    public int GetProductID()
    {
        return _productID;
    }
    public int GetQuantity()
    {
        return _quantity;
    }
    public decimal GetPrice()
    {
        return _price;
    }
}
