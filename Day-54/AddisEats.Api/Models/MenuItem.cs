using AddisEats.Api.Validation;

namespace AddisEats.Api.Models
{
public class MenuItem
{
public int Id { get; set; }
public string Name { get; set; } = string.Empty;
public string Category { get; set; } = string.Empty;

[EtbAmount]
public decimal PriceEtb { get; set; }
}
}
