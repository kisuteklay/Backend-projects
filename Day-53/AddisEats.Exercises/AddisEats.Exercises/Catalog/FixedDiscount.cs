namespace AddisEats.Catalog;

public class FixedDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount - 50m;
}