namespace API.Models;

public class OrderItem
{
    public int OrderID { get; init; }
    public int ItemID { get; init; }
    public int Amount { get; init; }
    public double UnitPrice { get; init; }

    public Order Order { get; init; } = null!;
    public Item Item { get; init; } = null!;
}