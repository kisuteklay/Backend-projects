using AddisEats.Api.Models;

namespace AddisEats.Api.Services
{
public class OrderService : IOrderService
{
private readonly IMenuService _menuService;

// In-memory storage for this learning project.
private static readonly List<Order> Orders = new();
private static int _nextId = 1;

public OrderService(IMenuService menuService)
{
_menuService = menuService;
}

public Result<Order> Place(CreateOrderRequest request)
{
// This sample project has one seeded restaurant: ID 1.
if (request.RestaurantId != 1)
return Result<Order>.Fail(
"RESTAURANT_NOT_FOUND",
"The selected restaurant was not found.", 404);

// Demonstrates a business rule that can change with restaurant state.
bool restaurantIsOpen = true;
if (!restaurantIsOpen)
return Result<Order>.Fail(
"RESTAURANT_CLOSED",
"The restaurant is currently closed.", 409);

// A customer may have no more than five unfinished orders.
int openOrders = Orders.Count(o =>
o.Phone == request.Phone);

if (openOrders >= 5)
return Result<Order>.Fail(
"CUSTOMER_ORDER_LIMIT",
"You already have the maximum number of open orders.", 409);

var orderItems = new List<OrderItem>();

foreach (var line in request.Items)
{
var menuItem = _menuService.GetById(line.MenuItemId);

if (menuItem is null)
return Result<Order>.Fail(
"MENU_ITEM_NOT_IN_RESTAURANT",
"A selected menu item is not available at this restaurant.",
422);

orderItems.Add(new OrderItem
{
MenuItemId = menuItem.Id,
Name = menuItem.Name,
Qty = line.Qty,
UnitPriceEtb = menuItem.PriceEtb,
LineTotalEtb = menuItem.PriceEtb * line.Qty
});
}

decimal subtotal = orderItems.Sum(i => i.LineTotalEtb);
decimal deliveryFee = 50m;

var order = new Order
{
Id = _nextId++,
RestaurantId = request.RestaurantId,
Area = request.Area,
Phone = request.Phone,
Items = orderItems,
SubtotalEtb = subtotal,
DeliveryFeeEtb = deliveryFee,
TotalEtb = subtotal + deliveryFee,
CreatedAt = DateTime.UtcNow
};

Orders.Add(order);
return Result<Order>.Ok(order);
}

public Order? GetById(int id) =>
Orders.FirstOrDefault(o => o.Id == id);
}
}
