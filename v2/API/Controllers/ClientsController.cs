namespace API.Controllers;

using API.DTOs;
using API.Services;

public class ClientsController : APIController<ClientRequest, ClientResponse>
{
    public ClientsController(IClientService service) : base(service)
    {
    }

    protected override Guid GetID(ClientResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No client with ID {id} was found.";
    }
}