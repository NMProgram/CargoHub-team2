namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _service;

    public SuppliersController(ISupplierService service)
    {
        _service = service;
    }

    [HttpGet("{id:int}")]
    public IActionResult GetByID(int id)
    {
        SupplierResponse? supplier = _service.GetByID(id);
        if (supplier == null) return NotFound($"No supplier with ID {id} was found.");
        return Ok(supplier);
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        ICollection<SupplierResponse> suppliers = _service.GetAll();
        if (suppliers.Count == 0) return NoContent();
        return Ok(suppliers);

    }

    [HttpGet("{id:int}/items")]
    public IActionResult GetAllSupplierItems(int id)
    {
        SupplierResponse? supplier = _service.GetByID(id);
        if (supplier is null) return NotFound($"No supplier with ID {id} was found.");

        ICollection<ItemResponse> items = supplier.Items;
        if (items.Count == 0) return NoContent();

        return Ok(items);
    }


}