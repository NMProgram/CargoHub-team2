namespace API.DTOs;

public record ContactResponse
{
    public int ID { get; init; }
    public required string Name { get; init; }
    public required string PhoneNumber { get; init; }
    public string? EmailAddress { get; init; }
}