namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class LocationsController : APIController<LocationRequest, LocationResponse>
{
    public LocationsController(ILocationService service) : base(service)
    {
    }

    [Authorize(Roles = "Facility Manager")]
    public override IActionResult Create(LocationRequest request)
    {
        return base.Create(request);
    }

    [Authorize(Roles = "Facility Manager")]
    public override IActionResult Update(Guid id, LocationRequest request)
    {
        return base.Update(id, request);
    }

    [Authorize(Roles = "Facility Manager")]
    public override IActionResult DeleteByID(Guid id)
    {
        return base.DeleteByID(id);
    }

    protected override Guid GetID(LocationResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No location with ID {id} was found.";
    }
}