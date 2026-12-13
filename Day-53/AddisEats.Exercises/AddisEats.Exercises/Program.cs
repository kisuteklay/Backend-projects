
class Program
{
    static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }

        Console.WriteLine($"Valid amount: {amount} ETB");
    }

    static void Main()
    {
        Console.WriteLine("--- Valid amount ---");

        try
        {
            ValidateAmount(500m);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Finally block executed.");
        }

        Console.WriteLine("\n--- Invalid amount ---");

        try
        {
            ValidateAmount(-100m);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Finally block executed.");
        }
    }
}
