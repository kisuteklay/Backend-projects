using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Tags("Orders")]
[Route("api/v1/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    /// <summary>Gets an order by its identifier.</summary>
    /// <param name="id">The order identifier.</param>
    [HttpGet("{id:int:min(1)}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<OrderDto> GetById(int id)
    {
        var order = _orders.GetById(id);

        if (order is null)
            return NotFound(Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Order not found",
                detail: $"No order was found with ID {id}."));

        return order.ToDto();
    }

    /// <summary>Creates a new restaurant order.</summary>
    /// <remarks>Example: restaurant 1, delivery area Bole, quantity 2.</remarks>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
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

    /// <summary>Updates the status of an existing order.</summary>
    /// <param name="id">The order identifier.</param>
    [HttpPatch("{id:int:min(1)}/status")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<OrderDto> UpdateStatus(
        int id,
        [FromBody] UpdateOrderStatusRequest request)
    {
        var order = _orders.UpdateStatus(id, request.Status);

        if (order is null)
            return NotFound(Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Order not found",
                detail: $"No order was found with ID {id}."));

        return order.ToDto();
    }
}


