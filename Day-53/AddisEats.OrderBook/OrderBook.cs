namespace AddisEats.OrderBook;

public class OrderBook
{
    private readonly List<Order> orders = new();

    public void AddOrder(Order order)
    {
        orders.Add(order);
    }

    public IEnumerable<Order> GetOrdersForArea(string area)
    {
        return orders
            .Where(o => o.Area == area)
            .OrderByDescending(o => o.Total);
    }

    public decimal GetTotalRevenue()
    {
        return orders.Sum(o => o.Total);
    }

    public string GetBusiestCategory()
    {
        return orders
            .SelectMany(o => o.Lines)
            .GroupBy(line => line.Item.Category)
            .OrderByDescending(g => g.Sum(line => line.Quantity))
            .ThenBy(g => g.Key)
            .Select(g => g.Key)
            .FirstOrDefault() ?? "No orders";
    }

    public IEnumerable<Order> GetPage(int pageNumber)
    {
        if (pageNumber < 1)
            throw new ArgumentException("Page number must be at least 1.");

        return orders
            .OrderByDescending(o => o.Total)
            .ThenBy(o => o.CustomerName)
            .Skip((pageNumber - 1) * 5)
            .Take(5);
    }
}