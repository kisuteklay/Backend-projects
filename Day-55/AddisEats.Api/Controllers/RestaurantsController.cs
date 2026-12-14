using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Tags("Restaurants")]
[Route("api/v1/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _service;
    private readonly IMenuService _menu;

    public RestaurantsController(
        IRestaurantService service,
        IMenuService menu)
    {
        _service = service;
        _menu = menu;
    }

    /// <summary>Gets restaurants with optional filters and pagination.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<RestaurantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<PagedResult<RestaurantDto>> GetAll(
        [FromQuery] RestaurantQuery query)
    {
        query.Page = Math.Max(query.Page, 1);
        query.Limit = Math.Clamp(query.Limit, 1, 100);

        var results = _service.Search(query)
            .Select(r => r.ToDto())
            .ToList();

        var response = new PagedResult<RestaurantDto>(
            results,
            query.Page,
            query.Limit,
            _service.CountAll(query)
        );

        return Ok(response);
    }

    /// <summary>Gets one restaurant by its identifier.</summary>
    /// <param name="id">The restaurant identifier.</param>
    [HttpGet("{id:int:min(1)}")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<RestaurantDto> GetOne(int id)
    {
        var found = _service.GetById(id);

        if (found is null)
            return NotFound(Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Restaurant not found",
                detail: $"No restaurant was found with ID {id}."));

        return found.ToDto();
    }

    /// <summary>Gets the menu items for a restaurant.</summary>
    /// <param name="id">The restaurant identifier.</param>
    /// <param name="category">Optional menu category filter.</param>
    [HttpGet("{id:int:min(1)}/menu")]
    [ProducesResponseType(typeof(List<MenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public IActionResult GetMenu(
        int id,
        [FromQuery] string? category)
    {
        if (_service.GetById(id) is null)
            return NotFound(Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Restaurant not found",
                detail: $"No restaurant was found with ID {id}."));

        var items = _menu.ForRestaurant(id, category)
            .Select(m => m.ToDto())
            .ToList();

        return Ok(items);
    }
}

