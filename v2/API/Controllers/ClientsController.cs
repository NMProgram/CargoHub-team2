using API.DTOs;
namespace API.Controllers;

using API.Services;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _service;

    public ClientsController(IClientService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<ClientResponse> GetAll()
    {
        ICollection<ClientResponse> clients = _service.GetAll();
        return clients.Count == 0 ? NoContent() : Ok(clients);
    }

    [HttpGet("{id:int}")]
    public ActionResult<ClientResponse> GetByID(int id)
    {
        ClientResponse? client = _service.GetByID(id);
        return client is null ? NotFound($"No client with ID {id} was found.") : Ok(client);
    }
}