namespace API.DTOs;

public record AddressResponse
{
    public int ID { get; init; }
    public required string StreetAddress { get; set; }
    public required string City { get; set; }
    public required string ZipCode { get; set; }
    public required string Province { get; set; }
    public required string Country { get; set; }
}