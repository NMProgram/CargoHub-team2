namespace API.DTOs;

public record AddressResponse
{
    public int ID { get; init; }
    public required string StreetAddress { get; init; }
    public required string City { get; init; }
    public required string ZipCode { get; init; }
    public required string Province { get; init; }
    public required string Country { get; init; }
}

public record CreateAddressRequest
{
    public required string StreetAddress { get; init; }
    public required string City { get; init; }
    public required string ZipCode { get; init; }
    public required string Province { get; init; }
    public required string Country { get; init; }
}

public record UpdateAddressRequest
{
    public required string StreetAddress { get; init; }
    public required string City { get; init; }
    public required string ZipCode { get; init; }
    public required string Province { get; init; }
    public required string Country { get; init; }
}