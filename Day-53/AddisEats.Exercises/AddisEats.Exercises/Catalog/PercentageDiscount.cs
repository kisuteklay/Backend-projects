namespace AddisEats.Catalog;

public class PercentageDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.90m;
}