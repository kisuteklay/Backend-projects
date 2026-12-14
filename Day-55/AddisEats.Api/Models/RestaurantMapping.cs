using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Models;

public static class RestaurantMapping
{
    public static RestaurantDto ToDto(this Restaurant restaurant)
    {
        return new RestaurantDto(
            restaurant.Id,
            restaurant.Name,
            restaurant.Area,
            restaurant.DeliveryFeeEtb
        );
    }

    public static MenuItemDto ToDto(this MenuItem item)
    {
        return new MenuItemDto(
            item.Id,
            item.Name,
            item.Category,
            item.PriceEtb
        );
    }
}
