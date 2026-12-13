
// AddisEats Top-Up Calculator

string[] customerNames = new string[5];
string[] networks = new string[5];
decimal[] amounts = new decimal[5];

for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"\n--- Customer {i + 1} ---");

    Console.Write("Enter customer name: ");
    customerNames[i] = Console.ReadLine() ?? "";

    while (true)
    {
        Console.Write("Enter network (Ethio Telecom or Safaricom): ");
        string? network = Console.ReadLine();

        if (network == "Ethio Telecom" || network == "Safaricom")
        {
            networks[i] = network;
            break;
        }

        Console.WriteLine("Invalid network. Try again.");
    }


    while(true)
{
        Console.Write("Enter top-up amount in ETB: ");
        string? input = Console.ReadLine();

        if (decimal.TryParse(input, out decimal amount) &&
            amount > 0 && amount <= 5000)
        {
            amounts[i] = amount;
            break;
        }

        Console.WriteLine("Invalid amount. Enter an amount between 1 and 5000 ETB.");
    }
}

decimal grandTotal = 0m;
decimal totalBonus = 0m;
Console.WriteLine("\n--- TOP-UP BONUS CALCULATION ---");

Console.WriteLine(
    $"{"Customer",-15} {"Network",-15} {"Top-up",10} {"Bonus",10} {"Final",12}");
Console.WriteLine(new string('-', 68));

for (int i = 0; i < 5; i++)
{
    decimal bonusRate = networks[i] switch
    {
        "Ethio Telecom" => 0.05m,
        "Safaricom" => 0.03m,
        _ => 0m
    };

    decimal bonus = amounts[i] * bonusRate;

    if (amounts[i] >= 1000)
    {
        bonus += 20m;
    }

    decimal finalAmount = amounts[i] + bonus;

    grandTotal += finalAmount;
    totalBonus += bonus;

    Console.WriteLine(
    $"{customerNames[i],-15} {networks[i],-15} " +
    $"{amounts[i],10:N2} {bonus,10:N2} {finalAmount,12:N2}");
}

Console.WriteLine("\n--- GRAND TOTAL ---");
Console.WriteLine($"Total bonuses: {totalBonus:N2} ETB");
Console.WriteLine($"Grand total: {grandTotal:N2} ETB");

