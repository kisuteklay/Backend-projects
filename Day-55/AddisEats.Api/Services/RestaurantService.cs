using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private readonly AddisEatsData _data;

    public RestaurantService(AddisEatsData data)
    {
        _data = data;
    }

    public IReadOnlyList<Restaurant> Search(string? area, int page, int limit)
    {
        page = Math.Max(page, 1);
        limit = Math.Clamp(limit, 1, 100);

        var query = _data.Restaurants.Where(r => r.IsActive);

        if (!string.IsNullOrWhiteSpace(area))
        {
            query = query.Where(r =>
                r.Area.Equals(area.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        return query
            .OrderBy(r => r.Name)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToList();
    }

    public Restaurant? GetById(int id)
    {
        return _data.Restaurants.FirstOrDefault(
            r => r.Id == id && r.IsActive);
    }

    public int CountAll(string? area)
    {
        var query = _data.Restaurants.Where(r => r.IsActive);

        if (!string.IsNullOrWhiteSpace(area))
        {
            query = query.Where(r =>
                r.Area.Equals(area.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        return query.Count();
    }
}
