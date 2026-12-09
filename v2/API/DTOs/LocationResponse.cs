namespace API.DTOs;

public record LocationResponse
{
    public required int ID { get; init; }
    public int WarehouseID { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }

    // public Warehouse Warehouse { get; init; } = null;
    // public ICollection<Item> Items { get; init; } = [];
}

