namespace API.DTOs;

public record ItemPreservationResponse
{
    public required int ID { get; init; }
    public required string Name { get; init; }
}

public record ItemPreservationRequest
{

}