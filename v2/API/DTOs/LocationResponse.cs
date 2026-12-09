namespace API.DTOs;

using API.Models;

public record LocationResponse
{
    public required int ID { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }

    // public Warehouse Warehouse { get; init; } = null;
    public ICollection<Item> Items { get; init; } = [];
}

