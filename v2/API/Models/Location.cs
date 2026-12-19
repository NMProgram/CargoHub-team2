namespace API.Models;

public class Location
{
    public Guid ID { get; init; }
    public Guid WarehouseID { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public Warehouse Warehouse { get; init; } = null!;
    public ICollection<Item> Items { get; init; } = [];
}