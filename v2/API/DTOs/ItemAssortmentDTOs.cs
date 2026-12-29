namespace API.DTOs;

public record ItemAssortmentResponse
{
    public required Guid ID { get; init; }
    public required string Name { get; init; }
}

public record ItemAssortmentRequest
{
}