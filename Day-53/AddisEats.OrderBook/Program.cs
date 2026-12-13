using AddisEats.OrderBook;

var burger = new MenuItem(1, "Burger", "Fast Food", 300m);
var pizza = new MenuItem(2, "Pizza", "Fast Food", 500m);
var coffee = new MenuItem(3, "Coffee", "Drinks", 100m);
var cake = new MenuItem(4, "Cake", "Desserts", 200m);

var orderBook = new OrderBook();

orderBook.AddOrder(new Order("Sara", "Bole",
    new List<OrderLine>
    {
        new(burger, 2),
        new(coffee, 1)
    }));

orderBook.AddOrder(new Order("Abel", "Piassa",
    new List<OrderLine>
    {
        new(pizza, 1),
        new(cake, 2)
    }));

orderBook.AddOrder(new Order("Marta", "Bole",
    new List<OrderLine>
    {
        new(pizza, 2),
        new(coffee, 2)
    }));

orderBook.AddOrder(new Order("Dawit", "Kazanchis",
    new List<OrderLine>
    {
        new(burger, 1),
        new(cake, 1)
    }));

orderBook.AddOrder(new Order("Hana", "Bole",
    new List<OrderLine>
    {
        new(pizza, 1),
        new(burger, 1)
    }));

orderBook.AddOrder(new Order("Yonas", "Piassa",
    new List<OrderLine>
    {
        new(coffee, 3),
        new(cake, 2)
    }));

Console.WriteLine("--- Bole Orders ---");
orderBook.GetOrdersForArea("Bole")
    .ToList()
    .ForEach(o => Console.WriteLine($"{o.CustomerName}: {o.Total} ETB"));

Console.WriteLine($"\nTotal Revenue: {orderBook.GetTotalRevenue()} ETB");

Console.WriteLine($"Busiest Category: {orderBook.GetBusiestCategory()}");

Console.WriteLine("\n--- Page 2 ---");
orderBook.GetPage(2)
    .ToList()
    .ForEach(o => Console.WriteLine($"{o.CustomerName}: {o.Total} ETB"));