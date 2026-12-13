namespace AddisEats.Catalog;

public class AmountValidator
{
    public void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        Console.WriteLine($"Valid amount: {amount} ETB");
    }
}