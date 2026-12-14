namespace AddisEats.Api.Models.Dtos;

/// <summary>
/// Public menu item information.
/// </summary>
/// <param name="Id">Unique menu item identifier.</param>
/// <param name="Name">Menu item name.</param>
/// <param name="Category">Menu category, such as Main Course.</param>
/// <param name="PriceEtb">Price in Ethiopian birr.</param>
public record MenuItemDto(
    int Id,
    string Name,
    string Category,
    decimal PriceEtb
);
