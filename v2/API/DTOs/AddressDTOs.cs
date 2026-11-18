namespace API.DTOs;

public record AddressResponse
{
    public required string StreetAddress { get; init; }
    public required string City { get; init; }
    public required string ZipCode { get; init; }
    public required string Province { get; init; }
    public required string Country { get; init; }
}