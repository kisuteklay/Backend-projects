
using System;
using System.Collections.Generic;
using System.Linq;

class Order
{
    public string CustomerName { get; set; } = "";
    public string Area { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime OrderDate { get; set; }
}

class Program
{
    static void Main()
    {
        var orders = new List<Order>
        {
            new Order { CustomerName = "Sara", Area = "Bole", Amount = 600m, OrderDate = new DateTime(2026, 12, 1) },
            new Order { CustomerName = "Abel", Area = "Bole", Amount = 300m, OrderDate = new DateTime(2026, 12, 2) },
            new Order { CustomerName = "Marta", Area = "Kazanchis", Amount = 800m, OrderDate = new DateTime(2026, 12, 3) },
            new Order { CustomerName = "Dawit", Area = "Kazanchis", Amount = 450m, OrderDate = new DateTime(2026, 12, 4) },
            new Order { CustomerName = "Hana", Area = "Bole", Amount = 750m, OrderDate = new DateTime(2026, 12, 5) },
            new Order { CustomerName = "Yonas", Area = "Piassa", Amount = 200m, OrderDate = new DateTime(2026, 12, 6) }
        };

        // 1. Bole orders over 500 ETB
        var boleOrders = orders
            .Where(o => o.Area == "Bole" && o.Amount > 500m);

        Console.WriteLine("Bole orders over 500 ETB:");
        boleOrders.ToList().ForEach(o =>
            Console.WriteLine($"{o.CustomerName}: {o.Amount} ETB"));

        // 2. Customer names alphabetically
        var names = orders
            .Select(o => o.CustomerName)
            .OrderBy(name => name);

        Console.WriteLine("\nCustomers alphabetically:");
        names.ToList().ForEach(name => Console.WriteLine(name));

        // 3. Total revenue for Kazanchis
        var revenue = orders
            .Where(o => o.Area == "Kazanchis")
            .Sum(o => o.Amount);

        Console.WriteLine($"\nKazanchis revenue: {revenue} ETB");

        // 4. Page 3, 10 orders per page, newest first
        int pageNumber = 3;
        int pageSize = 10;

        var page = orders
            .OrderByDescending(o => o.OrderDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        Console.WriteLine("\nPage 3:");
        page.ToList().ForEach(o =>
            Console.WriteLine($"{o.CustomerName}: {o.OrderDate:yyyy-MM-dd}"));
    }
}
