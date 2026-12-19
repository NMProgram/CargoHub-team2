namespace API.Models;

public class Transfer
{
    public Guid ID { get; init; }
    public Guid FromLocationID { get; init; }
    public Guid ToLocationID { get; init; }
    public bool IsScheduled { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public Location FromLocation { get; init; } = null!;
    public Location ToLocation { get; init; } = null!;

    public ICollection<Item> Items { get; init; } = [];
}