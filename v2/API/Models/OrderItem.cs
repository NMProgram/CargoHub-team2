namespace API.Models;

public class OrderItem
{
    public Guid OrderID { get; init; }
    public Guid ItemID { get; init; }
    public int Amount { get; init; }
    public double UnitPrice { get; init; }

    public Order Order { get; init; } = null!;
    public Item Item { get; init; } = null!;
}