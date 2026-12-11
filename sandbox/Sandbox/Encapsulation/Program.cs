using System;
using System.Collections.Generic;
using System.Dynamic;
class Program
{
    static void Main(string[] args)
    {
        List<Product> products1 = new List<Product>();
        List<Product> products2 = new List<Product>();
        Address address1 = new Address("100 Rhododendron Dr", "Acworth", "GA", 30102, "United States of America");
        Address address2 = new Address("6695 Rue Belouizdad Apt 866", "Sétif", "Djelfa", 54482, "Algeria");
        Customer customer1 = new Customer("Matthew Loveland", address1);
        Customer customer2 = new Customer("Fatiha Bencheikh", address2);
        Order order1 = new Order(products1, customer1);
        order1.AddProduct("Reading Glasses", 201, 39.99m, 1);
        order1.AddProduct("Spalding Basketball", 3054, 19.99m, 3);
        order1.AddProduct("Great Value Rice (5 lbs)", 388, 3.52m, 8);
        Order order2 = new Order(products2, customer2);
        order2.AddProduct("Disney Lamp", 1788, 39.99m, 1);
        order2.AddProduct("Gaming Keyboard", 2451, 109.99m, 1);
        order2.AddProduct("Metronome", 648, 12.99m, 2);

        Console.WriteLine(order1.ShippingLabel());
        Console.WriteLine(order1.PackingLabel());
        Console.WriteLine($"Total price: ${order1.CalculateCost()}");
        Console.WriteLine("~~~");
        Console.WriteLine();
        Console.WriteLine(order2.ShippingLabel());
        Console.WriteLine(order2.PackingLabel());
        Console.WriteLine($"Total price: ${order2.CalculateCost()}");
    }

}