namespace AddisEats.Api.Models.Dtos;

/// <summary>
/// Public restaurant information. Private owner information is excluded.
/// </summary>
/// <param name="Id">Unique restaurant identifier.</param>
/// <param name="Name">Restaurant name, for example Addis Eats Kitchen.</param>
/// <param name="Area">Restaurant location, for example Bole.</param>
/// <param name="DeliveryFeeEtb">Delivery fee in Ethiopian birr.</param>
public record RestaurantDto(
    int Id,
    string Name,
    string Area,
    decimal DeliveryFeeEtb
);
