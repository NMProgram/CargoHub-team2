namespace UnitTests.Controllers;

using API.Controllers;
using API.DTOs;
using API.Errors;
using API.Factories;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Mvc;

using Moq;

public class ClientControllersTests
{
    private readonly Mock<IClientService> _mock = new Mock<IClientService>();

    [Fact]
    public void GetAll_Clients_ReturnsOKStatusWithClients()
    {
        // Given
        ICollection<ClientResponse> clients = [
            ClientFactory.ToResponse(ClientFactory.ExampleClient1),
            ClientFactory.ToResponse(ClientFactory.ExampleClient2),
        ];
        _mock.Setup(r => r.GetAll()).Returns(clients);
        ClientsController controller = new ClientsController(_mock.Object);

        // When
        IActionResult results = controller.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(results);
        Assert.Equal(clients, httpResponse.Value);
    }

    [Fact]
    public void GetAll_NoClients_ReturnsNoContentStatus()
    {
        // Given
        _mock.Setup(r => r.GetAll()).Returns([]);
        ClientsController controller = new ClientsController(_mock.Object);

        // When
        IActionResult results = controller.GetAll();

        // Then
        Assert.IsType<NoContentResult>(results);
    }

    [Fact]
    public void GetByID_Client_ReturnsOkStatusWithClient()
    {
        // Given
        ClientResponse client = ClientFactory.ToResponse(ClientFactory.ExampleClient1);
        _mock.Setup(r => r.GetByID(client.ID)).Returns(client);
        ClientsController controller = new ClientsController(_mock.Object);

        // When
        IActionResult response = controller.GetByID(client.ID);

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response);
        ClientResponse result = Assert.IsType<ClientResponse>(httpResponse.Value);
        Assert.Equal(client, result);
    }

    [Fact]
    public void GetByID_NoClient_ReturnsNoContentStatus()
    {
        // Given
        ClientResponse client = ClientFactory.ToResponse(ClientFactory.ExampleClient1);
        _mock.Setup(r => r.GetByID(client.ID)).Returns(client);
        ClientsController controller = new ClientsController(_mock.Object);

        // When
        IActionResult response = controller.GetByID(Guid.NewGuid());

        // Then
        Assert.IsType<NotFoundObjectResult>(response);
    }

    [Fact]
    public void Create_ValidClient_ReturnsCreated()
    {
        // Setup
        ClientResponse exp = ClientFactory.ToResponse(ClientFactory.ExampleClient1);
        _mock.Setup(s => s.Create(It.IsAny<ClientRequest>()))
            .Returns(Result.Success(exp));
        
        // Given
        ClientsController ctr = new ClientsController(_mock.Object);

        // When
        IActionResult result = ctr.Create(It.IsAny<ClientRequest>());

        // Then
        CreatedAtActionResult response = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(exp, response.Value);
    }

    [Fact]
    public void Create_Conflict_ReturnsConflict()
    {
        // Setup
        Error exp = new ConflictError("Error");
        _mock.Setup(s => s.Create(It.IsAny<ClientRequest>()))
            .Returns(Result.Failure<ClientResponse>(exp));
        
        // Given
        ClientsController ctr = new ClientsController(_mock.Object);

        // When
        IActionResult result = ctr.Create(It.IsAny<ClientRequest>());

        // Then
        var response = Assert.IsType<ConflictObjectResult>(result);
        Assert.Equal(exp, response.Value);
    }

    [Fact]
    public void Create_NotFound_ReturnsNotFound()
    {
        // Setup
        Error exp = new NotFoundError("Error");
        _mock.Setup(s => s.Create(It.IsAny<ClientRequest>()))
            .Returns(Result.Failure<ClientResponse>(exp));
        
        // Given
        ClientsController ctr = new ClientsController(_mock.Object);

        // When
        IActionResult result = ctr.Create(It.IsAny<ClientRequest>());

        // Then
        var response = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(exp, response.Value);
    }

    [Fact]
    public void Create_LogicalError_ReturnsBadRequest()
    {
        // Setup
        Error exp = new LogicError("Error");
        _mock.Setup(s => s.Create(It.IsAny<ClientRequest>()))
            .Returns(Result.Failure<ClientResponse>(exp));
        
        // Given
        ClientsController ctr = new ClientsController(_mock.Object);

        // When
        IActionResult result = ctr.Create(It.IsAny<ClientRequest>());

        // Then
        var response = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(exp, response.Value);
    }
}