namespace API.DTOs;

public record CreateAddressDTO
{
    public string StreetAddress { get; init; } = string.Empty;

    public string City { get; init; } = string.Empty;

    public string ZipCode { get; init; } = string.Empty;

    public string Province { get; init; } = string.Empty;

    public string Country { get; init; } = string.Empty;
}