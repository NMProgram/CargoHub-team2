namespace API.Models;

public class Contact
{
    public Guid ID { get; init; }
    public required string Name { get; init; }
    public required string PhoneNumber { get; init; }
    public string? EmailAddress { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public ICollection<Supplier> Suppliers { get; init; } = [];
    public ICollection<Warehouse> Warehouses { get; init; } = [];
    public ICollection<Client> Clients { get; init; } = [];

}