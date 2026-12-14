using AddisEats.Api.Models;

namespace AddisEats.Api.Services
{
public interface IOrderService
{
Result<Order> Place(CreateOrderRequest request);
Order? GetById(int id);
}
}
