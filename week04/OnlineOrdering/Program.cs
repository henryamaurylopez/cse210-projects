using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Address address01 = new Address
        (
            "123 Carol street",
            "Salt Lake City",
            "UT",
            "USA"
        );
        Customer customer01 = new Customer("Joseph Smith", address01);

        Order order01 = new Order(customer01);

        order01.AddProduct(new Product("Plates", "1N01", 1000, 1));
        order01.AddProduct(new Product("Book Of Mormon", "M008", 35, 5));
        order01.AddProduct(new Product("Seer Stone", "S330", 20, 3));


        Address address02 = new Address
        (
            "Av. Sosa",
            "Moca",
            "Espaillat",
            "Dominican Republic"
        );
        Customer customer02 = new Customer("Joseph Smith", address01);

        Order order02 = new Order(customer01);

        order02.AddProduct(new Product("Arroz 10LB", "A001", 339.95, 1));
        order02.AddProduct(new Product("Habichuelas", "H002", 195, 2));
        order02.AddProduct(new Product("Carne", "M003", 265.27, 6));

        Console.WriteLine("========== ORDER 01 ==========");

        Console.WriteLine(order01.GetPackingLabel());
        Console.WriteLine(order01.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order01.GetTotalCost():F2}");

        Console.WriteLine("");

        Console.WriteLine("========== ORDER 02 ==========");

        Console.WriteLine(order02.GetPackingLabel());
        Console.WriteLine(order02.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order02.GetTotalCost():F2}");
    }
}