using AddisEats.Api.Models;

namespace AddisEats.Api.Models.Dtos;

/// <summary>
/// Order information returned by the Addis Eats API.
/// </summary>
/// <param name="Id">Unique order identifier.</param>
/// <param name="RestaurantId">Identifier of the restaurant.</param>
/// <param name="Area">Delivery area, such as Bole.</param>
/// <param name="Qty">Number of items in the order.</param>
/// <param name="Status">Current order status.</param>
/// <param name="CreatedAtUtc">Order creation time in UTC.</param>
public record OrderDto(
    int Id,
    int RestaurantId,
    string Area,
    int Qty,
    OrderStatus Status,
    DateTime CreatedAtUtc
);
