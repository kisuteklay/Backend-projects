using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models
{
public class CreateOrderRequest : IValidatableObject
{
[Range(1, int.MaxValue, ErrorMessage = "Please select a valid restaurant.")]
public int RestaurantId { get; set; }

[Required(ErrorMessage = "A delivery area is required.")]
[StringLength(60, MinimumLength = 2,
ErrorMessage = "Delivery area must be between 2 and 60 characters.")]
public string Area { get; set; } = "";

[Required(ErrorMessage = "A phone number is required.")]
[EthiopianMobile(ErrorMessage = "Enter a valid Ethiopian mobile number.")]
public string Phone { get; set; } = "";

[Required(ErrorMessage = "An order must contain items.")]
[MinLength(1, ErrorMessage = "An order needs at least one item.")]
public List<OrderLineRequest> Items { get; set; } = new();

public bool IsScheduled { get; set; }
public DateTime? ScheduledFor { get; set; }

public IEnumerable<ValidationResult> Validate(
ValidationContext validationContext)
{
if (IsScheduled && ScheduledFor is null)
{
yield return new ValidationResult(
"A scheduled order must include a scheduled date and time.",
new[] { nameof(ScheduledFor) });
}

if (!IsScheduled && ScheduledFor is not null)
{
yield return new ValidationResult(
"ScheduledFor can only be provided for scheduled orders.",
new[] { nameof(ScheduledFor) });
}
}
}

public class OrderLineRequest
{
[Range(1, int.MaxValue, ErrorMessage = "Please select a valid menu item.")]
public int MenuItemId { get; set; }

[Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50.")]
public int Qty { get; set; }
}
}
