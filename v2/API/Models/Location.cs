namespace API.Models;

public class Location
{
    public int ID { get; init; }
    public int WarehouseID { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public Warehouse Warehouse { get; init; } = null!;
    public Inventory Inventory { get; init; } = null!;
    public ICollection<Transfer> Transfers { get; init;} = [];
}