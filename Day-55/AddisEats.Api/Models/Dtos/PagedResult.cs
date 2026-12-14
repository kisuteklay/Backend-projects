namespace AddisEats.Api.Models.Dtos;

/// <summary>
/// A paginated collection of API results.
/// </summary>
/// <typeparam name="T">The type of items in the result.</typeparam>
/// <param name="Data">Items on the current page.</param>
/// <param name="Page">Current page number.</param>
/// <param name="PageSize">Maximum number of items per page.</param>
/// <param name="Total">Total number of matching items.</param>
public record PagedResult<T>(
    IReadOnlyList<T> Data,
    int Page,
    int PageSize,
    int Total
);
