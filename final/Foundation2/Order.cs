class Order
{
    List<Product> _products = new List<Product>();
    Customer _customer;
    
    public Order(List<Product> products, Customer customer)
    {
        _products = products;
        _customer = customer;
    }
    public void AddProduct(string name, int product_id, decimal price, int quantity)
    {
        Product newProduct = new Product(name, product_id, price, quantity);
        _products.Add(newProduct); 
    }
    public int ShippingCost()
    {
        int shippingCost = 0;
        
        if (_customer.GetIsUSA() == false)
        {
            shippingCost = 35;
        }
        else
        {
            shippingCost = 5;
        }
        
        return shippingCost;
    }
    public decimal CalculateCost()
    {
        decimal totalCost = 0;
        foreach (Product product in _products)
        {   
            totalCost += product.GetPrice() * product.GetQuantity();
        }
        return totalCost + ShippingCost();
    }
    public string PackingLabel()
    {
        string packingLabel = "";
        //list product name and product_id
        foreach (Product product in _products)
        {
            packingLabel += $"Product: {product.GetProductName()}\nID: {product.GetProductID()}\n";
        }
        return packingLabel;
    }
    public string ShippingLabel()
    {
        // list customer name and address
        
        return $"Name: {_customer.GetCustomerName()}\n{_customer.GetAddressDisplay()}";
    }
}