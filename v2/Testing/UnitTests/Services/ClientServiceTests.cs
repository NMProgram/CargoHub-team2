namespace UnitTests.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Bogoware.Monads;

using Moq;


public class ClientServiceTests
{
    private readonly Mock<IRepository<Client>> _mock = new Mock<IRepository<Client>>();

    [Fact]
    public void GetAll_Clients_ReturnsAllClients()
    {
        // Given
        Client[] expected = [ClientFactory.ExampleClient1, ClientFactory.ExampleClient2];

        _mock.Setup(r => r.FindAll()).Returns(expected);
        ClientService service = new ClientService(_mock.Object);

        // When
        ICollection<ClientResponse> results = service.GetAll();

        // Then
        Assert.Equal(expected.Select(ClientFactory.ToResponse), results);
    }

    [Fact]
    public void GetAll_NoClients_ReturnsEmptyArray()
    {
        // Given
        Client[] expected = [];
        _mock.Setup(r => r.FindAll()).Returns(expected);
        ClientService service = new ClientService(_mock.Object);

        // When
        ICollection<ClientResponse> response = service.GetAll();

        // Then
        Assert.Empty(response);
    }


    [Fact]
    public void GetByID_Client_ReturnsClientWithID()
    {
        // Given
        Guid id = Guid.NewGuid();
        Client expected = new Client { ID = id, Name = "Jumbo Jacobstraat" };
        _mock.Setup(r => r.FindFirst(client => client.ID == id)).Returns(expected);
        ClientService service = new ClientService(_mock.Object);

        // When
        Maybe<ClientResponse> response = service.GetByID(id);

        // Then
        Assert.NotNull(response.Value);
        Assert.Equal(id, response.Value.ID);
    }

    [Fact]
    public void GetByID_NoClient_ReturnsNull()
    {
        // Given
        Guid id = Guid.NewGuid();
        _mock.Setup(r => r.FindFirst(client => client.ID == id)).Returns((Client?)null);
        ClientService service = new ClientService(_mock.Object);

        // When
        Maybe<ClientResponse> response = service.GetByID(id);

        // Then
        Assert.True(response.IsNone);
    }

}