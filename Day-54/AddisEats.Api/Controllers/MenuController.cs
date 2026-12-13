using Microsoft.Extensions.Options;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly IMenuService _menuService;
        private readonly MenuOptions _menuOptions;
        public MenuController(
    IMenuService menuService,
    IOptions<MenuOptions> options)
        {
            _menuService = menuService;
            _menuOptions = options.Value;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] string? category)
        {
            var items = _menuService.GetAll(category)
                .Take(_menuOptions.DefaultPageSize)
                .ToList();

            return Ok(items);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = _menuService.GetById(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpPost]
        public IActionResult Add(MenuItem item)
        {
            if (item.PriceEtb <= 0)
                return BadRequest("Price must be greater than zero.");

            var createdItem = _menuService.Add(item);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdItem.Id },
                createdItem);
        }
    }
}