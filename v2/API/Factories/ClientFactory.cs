namespace API.Factories;

using API.DTOs;
using API.Models;

public static class ClientFactory
{
    public static ClientResponse ToResponse(Client client) => new ClientResponse
    {
        ID = client.ID,
        AddressID = client.AddressID,
        ContactID = client.ContactID,
        Name = client.Name,
    };

    public static Client ExampleClient1 => new Client
    {
        ID = 1,
        AddressID = 1,
        ContactID = 1,
        Name = "Jumbo Henkstraat",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    public static Client ExampleClient2 => new Client
    {
        ID = 2,
        AddressID = 2,
        ContactID = 2,
        Name = "Jumbo Jannekestraat",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };
}