decimal DeliveryFee(string area, bool isVip = false)
{
    if (isVip)
        return 0m;

    return area switch
    {
        "Bole" => 50m,
        "Piassa" => 65m,
        _ => 80m
    };
}

// 1. Positional arguments
decimal fee1 = DeliveryFee("Bole", true);

// 2. Named argument
decimal fee2 = DeliveryFee("Piassa", isVip: true);

// 3. Using the default parameter
decimal fee3 = DeliveryFee("Bole");

Console.WriteLine($"VIP Bole: {fee1} ETB");
Console.WriteLine($"VIP Piassa: {fee2} ETB");
Console.WriteLine($"Regular Bole: {fee3} ETB");
