namespace API.Models;

public class Address
{
    public Guid ID { get; init; }
    public required string StreetAddress { get; set; }
    public required string City { get; set; }
    public required string ZipCode { get; set; }
    public required string Province { get; set; }
    public required string Country { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; set; }

    public Warehouse Warehouse { get; init; } = null!;
    public Supplier Supplier { get; init; } = null!;
    public Client Client { get; init; } = null!;
}