namespace AddisEats.Api.Models.Dtos;

/// <summary>
/// Data required to create a new Addis Eats order.
/// </summary>
/// <param name="RestaurantId">Restaurant identifier, for example 1.</param>
/// <param name="Area">Delivery area, for example Bole or Piassa.</param>
/// <param name="Qty">Number of items ordered, for example 2.</param>
public record CreateOrderRequest(
    int RestaurantId,
    string Area,
    int Qty
);
