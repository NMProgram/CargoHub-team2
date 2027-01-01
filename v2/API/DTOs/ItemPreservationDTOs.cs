namespace API.DTOs;

public record ItemPreservationResponse
{
    public required Guid ID { get; init; }
    public required string Name { get; init; }
}

public record ItemPreservationRequest
{

}