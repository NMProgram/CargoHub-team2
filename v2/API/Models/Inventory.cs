namespace API.Models;

public class Inventory
{
    public int ItemID { get; init; }
    public int LocationID { get; init; }
    public int QuantityOnHand { get; init; }
    public int QuantityExpected { get; init; }
    public int QuantityOrdered { get; init; }
    public int QuantityAllocated { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public ICollection<Location> Locations { get; init; } = [];
    public ICollection<Item> Items { get; init; } = [];
}