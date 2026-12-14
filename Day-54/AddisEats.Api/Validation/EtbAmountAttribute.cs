using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Validation
{
public class EtbAmountAttribute : ValidationAttribute
{
protected override ValidationResult? IsValid(
object? value, ValidationContext context)
{
if (value is null) return ValidationResult.Success;

if (value is not decimal amount ||
amount <= 0 ||
decimal.Round(amount, 2) != amount)
{
return new ValidationResult(
"Amount must be greater than zero and have no more than two decimal places.");
}

return ValidationResult.Success;
}
}
}
