namespace API.Models;

public class Address
{
    public int ID { get; init; }
    public required string StreetAddress { get; init; }
    public required string City { get; init; }
    public required string ZipCode { get; init; }
    public required string Province { get; init; }
    public required string Country { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}