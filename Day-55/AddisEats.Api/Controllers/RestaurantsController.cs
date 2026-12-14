using AddisEats.Api.Models;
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
    public IActionResult GetAll(
        [FromQuery] string? area,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 20)
    {
        page = Math.Max(page, 1);
        limit = Math.Clamp(limit, 1, 100);

        var results = _service.Search(area, page, limit)
            .Select(r => r.ToDto())
            .ToList();

        return Ok(new
        {
            data = results,
            page,
            pageSize = limit,
            totalCount = _service.CountAll(area)
        });
    }

    [HttpGet("{id:int}")]
    public IActionResult GetOne(int id)
    {
        var found = _service.GetById(id);

        if (found is null)
        {
            return NotFound();
        }

        return Ok(found.ToDto());
    }

    [HttpGet("{id:int}/menu")]
    public IActionResult GetMenu(
        int id,
        [FromQuery] string? category)
    {
        if (_service.GetById(id) is null)
        {
            return NotFound();
        }

        var items = _menu.ForRestaurant(id, category)
            .Select(m => m.ToDto())
            .ToList();

        return Ok(items);
    }
}
