namespace API.DTOs;

public record ItemResponse
{
    public required int ID { get; init; }
    public required string Description { get; init; }
}