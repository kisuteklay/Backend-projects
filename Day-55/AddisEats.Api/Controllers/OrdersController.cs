using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    [HttpGet("{id:int:min(1)}")]
    public ActionResult<OrderDto> GetById(int id)
    {
        var order = _orders.GetById(id);

        if (order is null)
            return NotFound();

        return order.ToDto();
    }

    [HttpPost]
    public ActionResult<OrderDto> Create(
        [FromBody] CreateOrderRequest request)
    {
        var order = _orders.Place(
            request.RestaurantId,
            request.Area,
            request.Qty
        );

        return CreatedAtAction(
            nameof(GetById),
            new { id = order.Id },
            order.ToDto()
        );
    }

    [HttpPatch("{id:int:min(1)}/status")]
    public ActionResult<OrderDto> UpdateStatus(
        int id,
        [FromBody] UpdateOrderStatusRequest request)
    {
        var order = _orders.UpdateStatus(id, request.Status);

        if (order is null)
            return NotFound();

        return order.ToDto();
    }
}
