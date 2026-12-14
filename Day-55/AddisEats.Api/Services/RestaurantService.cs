using AddisEats.Api.Data;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private readonly AddisEatsData _data;

    public RestaurantService(AddisEatsData data)
    {
        _data = data;
    }

    private IQueryable<Restaurant> ApplyFilters(RestaurantQuery query)
    {
        var restaurants = _data.Restaurants
            .Where(r => r.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Area))
        {
            restaurants = restaurants.Where(r =>
                r.Area.Equals(query.Area.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        if (query.Areas.Count > 0)
        {
            restaurants = restaurants.Where(r =>
                query.Areas.Any(area =>
                    area.Equals(r.Area, StringComparison.OrdinalIgnoreCase)));
        }

        if (query.MaxFeeEtb.HasValue)
        {
            restaurants = restaurants.Where(r =>
                r.DeliveryFeeEtb <= query.MaxFeeEtb.Value);
        }

        return restaurants;
    }

    public IReadOnlyList<Restaurant> Search(RestaurantQuery query)
    {
        int page = Math.Max(query.Page, 1);
        int limit = Math.Clamp(query.Limit, 1, 100);

        return ApplyFilters(query)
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

    public int CountAll(RestaurantQuery query)
    {
        return ApplyFilters(query).Count();
    }
}
