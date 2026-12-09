namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly ILocationService _service;

    public LocationsController(ILocationService service)
    {
        _service = service;
    }


    [HttpGet]
    public ActionResult<LocationResponse> GetAll()
    {
        ICollection<LocationResponse> locations = _service.GetAll();
        return locations.Count == 0 ? NoContent() : Ok(locations);
    }

    [HttpGet("{id:int}")]
    public ActionResult<LocationResponse> GetByID(int id)
    {
        LocationResponse? location = _service.GetByID(id);
        return location is null ? NotFound($"No location with ID {id} was found.") : Ok(location);
    }
}