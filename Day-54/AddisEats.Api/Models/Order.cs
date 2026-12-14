namespace AddisEats.Api.Models
{
public class Order
{
public int Id { get; set; }
public int RestaurantId { get; set; }
public string Area { get; set; } = "";
public string Phone { get; set; } = "";
public List<OrderItem> Items { get; set; } = new();
public decimal SubtotalEtb { get; set; }
public decimal DeliveryFeeEtb { get; set; }
public decimal TotalEtb { get; set; }
public DateTime CreatedAt { get; set; }
}

public class OrderItem
{
public int MenuItemId { get; set; }
public string Name { get; set; } = "";
public int Qty { get; set; }
public decimal UnitPriceEtb { get; set; }
public decimal LineTotalEtb { get; set; }
}
}
