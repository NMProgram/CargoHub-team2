namespace API.Controllers;

using API.DTOs;
using API.Services;
using API.Monads;

using Microsoft.AspNetCore.Mvc;

public class LocationsController : APIController
{
    private readonly ILocationService _service;

    public LocationsController(ILocationService service)
    {
        _service = service;
    }

    public override IActionResult GetAll()
    {
        ICollection<LocationResponse> locations = _service.GetAll();
        return ToResponse(locations);
    }

    public override IActionResult GetByID(int id)
    {
        Maybe<LocationResponse> location = _service.GetByID(id);
        return ToResponse(location, $"No location with ID {id} was found.");
    }
}