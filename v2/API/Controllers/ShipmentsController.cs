namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ShipmentsController : ControllerBase
{
    private readonly IShipmentService _service;

    public ShipmentsController(IShipmentService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        ICollection<ShipmentResponse> shipments = _service.GetAll();
        return shipments.Count == 0 ? NoContent() : Ok(shipments);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetByID(int id)
    {
        ShipmentResponse? shipment = _service.GetByID(id);
        return shipment is null ? NotFound($"No shipment with ID {id} was found.") : Ok(shipment);
    }
}