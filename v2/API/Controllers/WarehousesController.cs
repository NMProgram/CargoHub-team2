namespace API.Controllers;

using API.DTOs;
using API.Monads;
using API.Services;

using Microsoft.AspNetCore.Mvc;

public class WarehousesController : APIController
{
    private readonly IWarehouseService _service;

    public WarehousesController(IWarehouseService service)
    {
        _service = service;
    }

    public override IActionResult GetAll()
    {
        ICollection<WarehouseResponse> results = _service.GetAll();
        return ToResponse(results);
    }

    public override IActionResult GetByID(int id)
    {
        Maybe<WarehouseResponse> result = _service.GetByID(id);
        return ToResponse(result, $"No warehouse with ID {id} was found");
    }

    [HttpGet("{id:int}/locations")]
    public IActionResult GetLocations(int id)
    {
        Maybe<WarehouseResponse> result = _service.GetByID(id);
        if (!result.HasValue)
        {
            return ToResponse(result, $"No warehouse with ID {id} was found");
        }

        return ToResponse(result.Value.Locations);
    }
}