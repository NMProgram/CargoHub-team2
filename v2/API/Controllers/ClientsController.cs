namespace API.Controllers;

using API.DTOs;
using API.Services;
using API.Monads;

using Microsoft.AspNetCore.Mvc;

public class ClientsController : APIController
{
    private readonly IClientService _service;

    public ClientsController(IClientService service)
    {
        _service = service;
    }

    public override IActionResult GetAll()
    {
        ICollection<ClientResponse> clients = _service.GetAll();
        return ToResponse(clients);
    }

    public override IActionResult GetByID(int id)
    {
        Maybe<ClientResponse> client = _service.GetByID(id);
        return ToResponse(client, $"No client with ID {id} was found.");
    }
}