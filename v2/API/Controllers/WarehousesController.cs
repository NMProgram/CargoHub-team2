namespace API.Controllers;

using API.DTOs;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class WarehousesController : APIController<WarehouseRequest, WarehouseResponse>
{
    public WarehousesController(IWarehouseService service) : base(service)
    {
    }

    [Authorize(Roles = "Facility Manager")]
    public override IActionResult Create(WarehouseRequest request)
    {
        return base.Create(request);
    }

    [Authorize(Roles = "Facility Manager")]
    public override IActionResult Update(Guid id, WarehouseRequest request)
    {
        return base.Update(id, request);
    }

    [Authorize(Roles = "Facility Manager")]
    public override IActionResult DeleteByID(Guid id)
    {
        return base.DeleteByID(id);
    }

    [HttpGet("{id:Guid}/locations")]
    public IActionResult GetLocations(Guid id)
    {
        Maybe<WarehouseResponse> result = Service.GetByID(id);
        return result.Match<IActionResult>(
            some => some.Locations.Count == 0 ? NoContent() : Ok(some.Locations),
            () => NotFound(GetNotFoundError(id))
        );
    }

    protected override Guid GetID(WarehouseResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No warehouse with ID {id} was found.";
    }
}