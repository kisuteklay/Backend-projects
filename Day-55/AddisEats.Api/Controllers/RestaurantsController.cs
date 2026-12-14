using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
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

    [HttpGet]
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

    [HttpGet("{id:int:min(1)}")]
    public ActionResult<RestaurantDto> GetOne(int id)
    {
        var found = _service.GetById(id);

        if (found is null)
            return NotFound();

        return found.ToDto();
    }

    [HttpGet("{id:int:min(1)}/menu")]
    public IActionResult GetMenu(
        int id,
        [FromQuery] string? category)
    {
        if (_service.GetById(id) is null)
            return NotFound();

        var items = _menu.ForRestaurant(id, category)
            .Select(m => m.ToDto())
            .ToList();

        return Ok(items);
    }
}
