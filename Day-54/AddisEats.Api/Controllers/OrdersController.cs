using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers
{
[ApiController]
[Route("api/v1/[controller]")]
public class OrdersController : ControllerBase
{
private readonly IOrderService _orderService;

public OrdersController(IOrderService orderService)
{
_orderService = orderService;
}

[HttpPost]
public IActionResult Place(CreateOrderRequest request)
{
var result = _orderService.Place(request);

if (!result.IsSuccess)
{
return Problem(
detail: result.Error!.Message,
title: result.Error.Code,
statusCode: result.Error.Status,
extensions: new Dictionary<string, object?>
{
["code"] = result.Error.Code
});
}

return CreatedAtAction(
nameof(GetById),
new { id = result.Value!.Id },
result.Value);
}

[HttpGet("{id:int}")]
public IActionResult GetById(int id)
{
var order = _orderService.GetById(id);

if (order is null)
return NotFound();

return Ok(order);
}
}
}
