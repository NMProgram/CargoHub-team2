namespace API.DTOs;

public record ShippingMethodResponse
{
    public required string Name { get; init; }
}