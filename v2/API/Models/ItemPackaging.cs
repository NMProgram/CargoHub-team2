namespace API.Models;

public class ItemPackaging
{
    public Guid ID { get; init; }
    public required string Name { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public ICollection<Item> Items { get; init; } = [];
}
