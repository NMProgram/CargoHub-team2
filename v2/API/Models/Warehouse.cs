namespace API.Models;

public class Warehouse
{
    public Guid ID { get; init; }
    public Guid AddressID { get; init; }
    public Guid ContactID { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public Address Address { get; init; } = null!;
    public Contact Contact { get; init; } = null!;

    public ICollection<Order> Orders { get; init; } = null!;
    public ICollection<Location> Locations { get; init; } = [];
}
