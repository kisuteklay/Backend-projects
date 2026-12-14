using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class OrderService : IOrderService
{
    private readonly List<Order> _orders = new();
    private readonly ILogger<OrderService> _logger;
    private int _nextId = 1;

    public OrderService(ILogger<OrderService> logger)
    {
        _logger = logger;
    }

    public Order? GetById(int id)
    {
        return _orders.FirstOrDefault(o => o.Id == id);
    }

    public Order Place(int restaurantId, string area, int qty)
    {
        var order = new Order
        {
            Id = _nextId++,
            RestaurantId = restaurantId,
            Area = area,
            Qty = qty,
            Status = OrderStatus.Placed,
            CreatedAtUtc = DateTime.UtcNow
        };

        _orders.Add(order);

        _logger.LogInformation(
            "Order {OrderId} placed for restaurant {RestaurantId} in {Area}",
            order.Id,
            order.RestaurantId,
            order.Area);

        return order;
    }

    public Order? UpdateStatus(int id, OrderStatus status)
    {
        var order = GetById(id);

        if (order is null)
            return null;

        order.Status = status;
        return order;
    }
}
