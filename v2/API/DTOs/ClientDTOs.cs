namespace API.DTOs;

public record ClientResponse
{
    public Guid ID { get; init; }
    public Guid AddressID { get; init; }
    public Guid ContactID { get; init; }
    public required string Name { get; init; }
}

public record ClientRequest
{

}