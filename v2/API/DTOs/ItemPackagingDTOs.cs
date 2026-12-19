namespace API.DTOs;

public record ItemPackagingResponse
{
    public required Guid ID { get; init; }
    public required string Name { get; init; }
}

public record ItemPackagingRequest
{

}