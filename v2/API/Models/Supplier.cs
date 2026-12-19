namespace API.Models;

public class Supplier
{
    public Guid ID { get; init; }
    public Guid AddressID { get; init; }
    public Guid ContactID { get; init; }
    public required string Name { get; init; }
    public required string Reference { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public Address Address { get; init; } = null!;
    public Contact Contact { get; init; } = null!;

    public ICollection<Item> Items { get; init; } = [];
}