namespace API.Models;

public class Inventory
{
    public Guid ItemID { get; init; }
    public Guid LocationID { get; init; }
    public int QuantityOnHand { get; init; }
    public int QuantityExpected { get; init; }
    public int QuantityOrdered { get; init; }
    public int QuantityAllocated { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public Location Location { get; init; } = null!;
    public Item Item { get; init; } = null!;
}