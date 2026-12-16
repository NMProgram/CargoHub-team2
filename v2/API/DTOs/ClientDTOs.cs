namespace API.DTOs;

public record ClientResponse
{
    public int ID { get; init; }
    public int AddressID { get; init; }
    public int ContactID { get; init; }
    public required string Name { get; init; }
}

public record ClientRequest
{

}