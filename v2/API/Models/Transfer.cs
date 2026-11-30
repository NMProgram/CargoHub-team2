namespace API.Models;

public class Transfer
{
    public int ID { get; init; }
    public int FromLocationID { get; init; }
    public int ToLocationID { get; init; }
    public bool IsScheduled { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public Location FromLocation { get; init; } = null!;
    public Location ToLocation { get; init; } = null!;

    public ICollection<Item> Items { get; init; } = [];
}