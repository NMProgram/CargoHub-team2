namespace API.DTOs;

public record ItemAssortmentResponse
{
    public required int ID { get; init; }
    public required string Name { get; init; }
}

public record ItemAssortmentRequest
{
}