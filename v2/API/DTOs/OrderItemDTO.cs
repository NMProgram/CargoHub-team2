namespace API.DTOs;

public record OrderItemResponse
{
    public Guid OrderID { get; init; }
    public Guid ItemID { get; init; }
    public int Amount { get; init; }
    public double UnitPrice { get; init; }
    public ItemResponse Item { get; init; } = null!;
}