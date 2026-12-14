namespace AddisEats.Api.Models.Dtos;

/// <summary>
/// Optional filters and pagination settings for restaurant searches.
/// </summary>
public class RestaurantQuery
{
    /// <summary>Filter by one area, for example Bole.</summary>
    public string? Area { get; set; }

    /// <summary>Filter by multiple areas, for example Bole and Piassa.</summary>
    public List<string> Areas { get; set; } = new();

    /// <summary>Maximum delivery fee in Ethiopian birr.</summary>
    public decimal? MaxFeeEtb { get; set; }

    /// <summary>Page number. Defaults to 1.</summary>
    public int Page { get; set; } = 1;

    /// <summary>Number of results per page. Defaults to 20.</summary>
    public int Limit { get; set; } = 20;
}
