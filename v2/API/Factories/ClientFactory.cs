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
        ID = Guid.NewGuid(),
        AddressID = Guid.NewGuid(),
        ContactID = Guid.NewGuid(),
        Name = "Jumbo Henkstraat",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    public static Client ExampleClient2 => new Client
    {
        ID = Guid.NewGuid(),
        AddressID = Guid.NewGuid(),
        ContactID = Guid.NewGuid(),
        Name = "Jumbo Jannekestraat",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };
}