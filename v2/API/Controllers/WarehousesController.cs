namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class WarehousesController : ControllerBase
{
    private readonly IWarehouseService _service;

    public WarehousesController(IWarehouseService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        ICollection<WarehouseResponse> results = _service.GetAll();
        return results.Count == 0 ? NoContent() : Ok(results);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetByID(int id)
    {
        WarehouseResponse? result = _service.GetByID(id);
        return result is null ? NotFound($"No warehouse with ID {id} was found.") : Ok(result);
    }

    [HttpGet("{id:int}/locations")]
    public IActionResult GetLocations(int id)
    {
        WarehouseResponse? result = _service.GetByID(id);
        return result is null ? NotFound($"No warehouse with ID {id} was found.") : Ok(result.Locations);
    }
}