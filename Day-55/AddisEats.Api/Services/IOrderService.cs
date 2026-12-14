using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Order? GetById(int id);
    Order Place(int restaurantId, string area, int qty);
    Order? UpdateStatus(int id, OrderStatus status);
}
