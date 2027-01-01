namespace API.Models;

public class Location
{
    public Guid ID { get; init; }
    public Guid WarehouseID { get; init; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; set; }

    public Warehouse Warehouse { get; set; } = null!;
    public ICollection<Item> Items { get; init; } = [];
}