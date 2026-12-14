using AddisEats.Api.Models;

namespace AddisEats.Api.Models.Dtos;

/// <summary>
/// Request to update the status of an existing order.
/// </summary>
/// <param name="Status">New order status, for example Preparing or Delivered.</param>
public record UpdateOrderStatusRequest(OrderStatus Status);
