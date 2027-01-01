namespace UnitTests.Services;

using API.DTOs;
using API.Errors;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Bogoware.Monads;

using Moq;


public class ClientServiceTests
{
    private readonly Mock<IRepository<Client>> _clients = new Mock<IRepository<Client>>();
    private readonly Mock<IRepository<Address>> _addresses = new Mock<IRepository<Address>>();
    private readonly Mock<IRepository<Contact>> _contacts = new Mock<IRepository<Contact>>();

    private static ClientRequest BaseRequest => new ClientRequest
    {
        AddressID = Guid.NewGuid(),
        ContactID = Guid.NewGuid(),
        Name = "Some Valid Name"
    };

    [Fact]
    public void GetAll_Clients_ReturnsAllClients()
    {
        // Given
        Client[] expected = [ClientFactory.ExampleClient1, ClientFactory.ExampleClient2];

        _clients.Setup(r => r.FindAll()).Returns(expected);
        ClientService service = new ClientService(_clients.Object, _addresses.Object, _contacts.Object);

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
        _clients.Setup(r => r.FindAll()).Returns(expected);
        ClientService service = new ClientService(_clients.Object, _addresses.Object, _contacts.Object);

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
        _clients.Setup(r => r.FindFirst(client => client.ID == id)).Returns(expected);
        ClientService service = new ClientService(_clients.Object, _addresses.Object, _contacts.Object);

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
        _clients.Setup(r => r.FindFirst(client => client.ID == id)).Returns((Client?)null);
        ClientService service = new ClientService(_clients.Object, _addresses.Object, _contacts.Object);

        // When
        Maybe<ClientResponse> response = service.GetByID(id);

        // Then
        Assert.True(response.IsNone);
    }

    [Fact]
    public void Create_ValidClient_AddsAndReturnsSuccess()
    {
        // Setup
        ClientRequest req = BaseRequest;

        _addresses.Setup(r => r.FindFirst(a => a.ID == req.AddressID))
            .Returns(AddressFactory.ExampleAddress1);

        _contacts.Setup(r => r.FindFirst(c => c.ID == req.ContactID))
            .Returns(ContactFactory.ExampleContact1);

        // Given
        ClientService service = new ClientService(_clients.Object, _addresses.Object, _contacts.Object);

        // When
        Result<ClientResponse> result = service.Create(req);

        // Then
        Assert.True(result.IsSuccess);
        _clients.Verify(r => r.Add(It.Is<Client>(c => c.Name == req.Name)), Times.Once());
        _clients.Verify(r => r.SaveChanges(), Times.Once());
    }

    [Fact]
    public void Create_AddressNotFound_ReturnsFailureWithNotFoundError()
    {
        // Setup
        ClientRequest req = BaseRequest;

        // Given
        ClientService service = new ClientService(_clients.Object, _addresses.Object, _contacts.Object);

        // When
        Result<ClientResponse> result = service.Create(req);

        // Then
        Assert.False(result.IsSuccess);
        Assert.IsType<NotFoundError>(result.Error);
        _clients.Verify(r => r.SaveChanges(), Times.Never());
    }

    [Fact]
    public void Create_ContactNotFound_ReturnsFailureWithNotFoundError()
    {
        // Setup
        ClientRequest req = BaseRequest;

        _addresses.Setup(r => r.FindFirst(a => a.ID == req.AddressID))
            .Returns(AddressFactory.ExampleAddress1);

        // Given
        ClientService service = new ClientService(_clients.Object, _addresses.Object, _contacts.Object);

        // When
        Result<ClientResponse> result = service.Create(req);

        // Then
        Assert.False(result.IsSuccess);
        Assert.IsType<NotFoundError>(result.Error);
        _contacts.Verify(r => r.FindFirst(c => c.ID == req.ContactID), Times.Once());
        _clients.Verify(r => r.SaveChanges(), Times.Never());
    }

    [Fact]
    public void Create_AddressInUse_ReturnsFailureWithConflictError()
    {
        // Setup
        ClientRequest req = BaseRequest;

        _clients.Setup(r => r.FindFirst(c => c.AddressID == req.AddressID))
            .Returns(ClientFactory.ExampleClient2);

        // Given
        ClientService service = new ClientService(_clients.Object, _addresses.Object, _contacts.Object);

        // When
        Result<ClientResponse> result = service.Create(req);

        // Then
        Assert.False(result.IsSuccess);
        Assert.IsType<ConflictError>(result.Error);
        _clients.Verify(r => r.SaveChanges(), Times.Never());
    }

}