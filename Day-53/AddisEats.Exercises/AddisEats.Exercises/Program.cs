class Restaurant
{
    public int Id { get; init; }
    public string Name { get; set; } = "";
    public string Area { get; set; } = "";

    public string DisplayName => $"{Name} ({Area})";
}

class Program
{
    static void Main()
    {
        var restaurant = new Restaurant
        {
            Id = 1,
            Name = "Addis Eats",
            Area = "Bole"
        };

        Console.WriteLine(restaurant.Id);
        Console.WriteLine(restaurant.Name);
        Console.WriteLine(restaurant.DisplayName);

        restaurant.Name = "Habesha Restaurant";

        Console.WriteLine(restaurant.DisplayName);
    }
}