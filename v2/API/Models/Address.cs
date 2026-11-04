namespace API.Models;

public class Address
{
    public int ID { get; init; }

    public string StreetAddress { get; init; } = string.Empty;

    public string City { get; init; } = string.Empty;

    public string ZipCode { get; init; } = string.Empty;

    public string Province { get; init; } = string.Empty;

    public string Country { get; init; } = string.Empty;
}