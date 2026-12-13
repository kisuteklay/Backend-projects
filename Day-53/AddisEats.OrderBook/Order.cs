namespace AddisEats.OrderBook;

public class Order
{
    public string CustomerName { get; set; }
    public string Area { get; set; }
    public List<OrderLine> Lines { get; set; }

    public decimal Total => Lines.Sum(line => line.Total);

    public Order(string customerName, string area, List<OrderLine> lines)
    {
        CustomerName = customerName;
        Area = area;
        Lines = lines;
    }
}