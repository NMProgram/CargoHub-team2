namespace API.Models;

public class Supplier
{
    public int ID { get; init; }
    public int AddressID { get; init; }
    public int ContactID { get; init; }
    public required string Name { get; init; }
    public required string Reference { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public Address Address { get; init; } = null!;
    public Contact Contact { get; init; } = null!;

    public ICollection<Item> Items { get; init; } = [];
}