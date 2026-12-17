namespace API.Controllers;

using API.DTOs;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Mvc;

public class WarehousesController : APIController<WarehouseRequest, WarehouseResponse>
{
    public WarehousesController(IWarehouseService service) : base(service)
    {
    }

    [HttpGet("{id:int}/locations")]
    public IActionResult GetLocations(int id)
    {
        Maybe<WarehouseResponse> result = Service.GetByID(id);
        return result.Match<IActionResult>(
            some => some.Locations.Count == 0 ? NoContent() : Ok(some.Locations),
            () => NotFound(GetNotFoundError(id))
        );
    }

    protected override int GetID(WarehouseResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(int id)
    {
        return $"No warehouse with ID {id} was found.";
    }
}