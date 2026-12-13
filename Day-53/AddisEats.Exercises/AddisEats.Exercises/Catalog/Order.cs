namespace AddisEats.Catalog;

public class Order
{
    public string CustomerName { get; set; } = "";
    public string Area { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime OrderDate { get; set; }
}