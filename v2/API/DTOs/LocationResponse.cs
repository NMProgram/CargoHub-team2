namespace API.DTOs;

public record LocationResponse
{
    public required int ID { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }

    // public WarehouseResponse Warehouse { get; init; } = null;
    public ICollection<ItemResponse> Items { get; init; } = [];
}

