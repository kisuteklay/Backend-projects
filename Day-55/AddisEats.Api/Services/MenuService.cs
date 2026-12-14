using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class MenuService : IMenuService
{
    private readonly AddisEatsData _data;

    public MenuService(AddisEatsData data)
    {
        _data = data;
    }

    public IReadOnlyList<MenuItem> ForRestaurant(int restaurantId, string? category)
    {
        if (!_data.MenusByRestaurantId.TryGetValue(restaurantId, out var items))
        {
            return Array.Empty<MenuItem>();
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            return items.ToList();
        }

        return items
            .Where(m => m.Category.Equals(
                category.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
