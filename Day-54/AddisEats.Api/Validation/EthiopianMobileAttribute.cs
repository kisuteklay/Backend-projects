using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Validation
{
public class EthiopianMobileAttribute : ValidationAttribute
{
private static readonly System.Text.RegularExpressions.Regex Pattern =
new(@"^(?:\+251|0)(?:9|7)\d{8}$",
System.Text.RegularExpressions.RegexOptions.Compiled);

protected override ValidationResult? IsValid(
object? value, ValidationContext context)
{
if (value is null) return ValidationResult.Success;

if (value is not string phone || !Pattern.IsMatch(phone))
return new ValidationResult(
"Enter a valid Ethiopian mobile number.");

return ValidationResult.Success;
}
}
}
