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
    public ActionResult<WarehouseResponse> GetAll()
    {
        ICollection<WarehouseResponse> warehouses = _service.GetAll();
        return warehouses.Count == 0 ? NoContent() : Ok(warehouses);
    }

    [HttpGet("{id:int}")]
    public ActionResult<WarehouseResponse> GetByID(int id)
    {
        WarehouseResponse? warehouse = _service.GetByID(id);
        return warehouse is null ? NotFound($"No warehouse with ID {id} was found.") : Ok(warehouse);
    }
}