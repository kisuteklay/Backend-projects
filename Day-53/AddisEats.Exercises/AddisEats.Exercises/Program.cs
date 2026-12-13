
interface IDiscountPolicy
{
    decimal Apply(decimal amount);
}

class PercentageDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount)
    {
        return amount * 0.90m;
    }
}

class FixedDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount)
    {
        return amount - 50m;
    }
}

class TwentyPercentDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount)
    {
        return amount * 0.80m;
    }
}

class Program
{
    static void ShowDiscount(IDiscountPolicy policy, decimal amount)
    {
        Console.WriteLine($"Final amount: {policy.Apply(amount)} ETB");
    }

    static void Main()
    {
        IDiscountPolicy percentage = new PercentageDiscount();
        IDiscountPolicy fixedDiscount = new FixedDiscount();
        IDiscountPolicy thirdPolicy = new TwentyPercentDiscount();

        ShowDiscount(percentage, 500m);
        ShowDiscount(fixedDiscount, 500m);
        ShowDiscount(thirdPolicy, 500m);
    }
}
