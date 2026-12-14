using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Models;

public static class OrderMapping
{
    public static OrderDto ToDto(this Order order)
    {
        return new OrderDto(
            order.Id,
            order.RestaurantId,
            order.Area,
            order.Qty,
            order.Status,
            order.CreatedAtUtc
        );
    }
}
