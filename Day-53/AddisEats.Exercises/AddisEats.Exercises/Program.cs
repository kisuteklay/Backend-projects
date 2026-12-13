using System;

class Program
{
    static void Describe(int number)
    {
        Console.WriteLine($"Integer: {number}");
    }

    static void Describe(string text)
    {
        Console.WriteLine($"String: {text}");
    }

    static void Describe(decimal amount)
    {
        Console.WriteLine($"Decimal: {amount} ETB");
    }

    static void Main()
    {
        Describe(25);
        Describe("Addis Eats");
        Describe(450.50m);
    }
}