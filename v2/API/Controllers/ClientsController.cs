namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class ClientsController : APIController<ClientRequest, ClientResponse>
{
    public ClientsController(IClientService service) : base(service)
    {
    }

    /// <inheritdoc/>
    /// <response code="400">If the request body is malformed.</response>
    /// <response code="404">
    /// If: the address is not found
    /// Or: the contact is not found
    /// </response>
    /// <response code="409">If the address is already in use.</response>
    /// <response code="403">If the user is not a shipping station user.</response>
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize(Roles = "Shipping Station User")]
    public override IActionResult Create(ClientRequest request)
    {
        return base.Create(request);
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