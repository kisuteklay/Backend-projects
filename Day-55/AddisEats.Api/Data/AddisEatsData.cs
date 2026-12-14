using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

public class AddisEatsData
{
    public List<Restaurant> Restaurants { get; } = new()
    {
        new() { Id=1, Name="Yod Abyssinia", Area="Bole", DeliveryFeeEtb=80m, OwnerPhone="+251911000001", CommissionRate=0.12m },
        new() { Id=2, Name="Kategna Restaurant", Area="Bole", DeliveryFeeEtb=70m, OwnerPhone="+251911000002", CommissionRate=0.10m },
        new() { Id=3, Name="Effoi Pizza", Area="Bole", DeliveryFeeEtb=60m, OwnerPhone="+251911000003", CommissionRate=0.15m },
        new() { Id=4, Name="Sishu", Area="Bole", DeliveryFeeEtb=65m, OwnerPhone="+251911000004", CommissionRate=0.12m },

        new() { Id=5, Name="Taitu Hotel Restaurant", Area="Piassa", DeliveryFeeEtb=50m, OwnerPhone="+251911000005", CommissionRate=0.10m },
        new() { Id=6, Name="Tomoca Cafe", Area="Piassa", DeliveryFeeEtb=40m, OwnerPhone="+251911000006", CommissionRate=0.08m },

        new() { Id=7, Name="Habesha 2000", Area="Kazanchis", DeliveryFeeEtb=55m, OwnerPhone="+251911000007", CommissionRate=0.12m },
        new() { Id=8, Name="Four Sisters Restaurant", Area="Kazanchis", DeliveryFeeEtb=60m, OwnerPhone="+251911000008", CommissionRate=0.11m },
        new() { Id=9, Name="La Parisienne", Area="Kazanchis", DeliveryFeeEtb=50m, OwnerPhone="+251911000009", CommissionRate=0.13m },

        new() { Id=10, Name="Lucy Gazebo", Area="Megenagna", DeliveryFeeEtb=70m, OwnerPhone="+251911000010", CommissionRate=0.12m },
        new() { Id=11, Name="Meskot Restaurant", Area="Megenagna", DeliveryFeeEtb=55m, OwnerPhone="+251911000011", CommissionRate=0.10m },
        new() { Id=12, Name="Family Burger", Area="Megenagna", DeliveryFeeEtb=45m, OwnerPhone="+251911000012", CommissionRate=0.09m }
    };

    public Dictionary<int, List<MenuItem>> MenusByRestaurantId { get; } = new();

    public AddisEatsData()
    {
        var templates = new (string Name, string Category, decimal Price)[]
        {
            ("Doro Wot", "Traditional", 450m),
            ("Siga Tibs", "Traditional", 550m),
            ("Shiro", "Traditional", 180m),
            ("Kitfo", "Traditional", 500m),
            ("Firfir", "Breakfast", 220m),
            ("Chechebsa", "Breakfast", 200m)
        };

        int menuId = 1;

        foreach (var restaurant in Restaurants)
        {
            MenusByRestaurantId[restaurant.Id] = new List<MenuItem>();

            foreach (var template in templates)
            {
                MenusByRestaurantId[restaurant.Id].Add(new MenuItem
                {
                    Id = menuId++,
                    RestaurantId = restaurant.Id,
                    Name = template.Name,
                    Category = template.Category,
                    PriceEtb = template.Price
                });
            }
        }
    }
}
