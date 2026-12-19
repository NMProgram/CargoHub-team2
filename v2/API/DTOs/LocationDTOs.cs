namespace API.DTOs;

public record LocationResponse
{
    public required Guid ID { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
}

public record LocationRequest
{

}