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
    public ActionResult<SupplierResponse> GetByID(int id)
    {
        SupplierResponse? supplier = _service.GetByID(id);
        if (supplier == null) return NotFound($"No supplier with ID {id} was found.");
        return Ok(supplier);
    }

    [HttpGet]
    public ActionResult<ICollection<SupplierResponse>> GetAll()
    {
        ICollection<SupplierResponse> suppliers = _service.GetAll();
        if (suppliers.Count == 0) return NoContent();
        return Ok(suppliers);

    }

    [HttpGet("{id:int}/items")]
    public async Task<IActionResult> GetAllSupplierItems(int id)
    {
        ICollection<ItemResponse> suppliersitems = _service.GetAllSupplierItems(id);
        if (suppliersitems.Count == 0) return NoContent();
        return Ok(suppliersitems);
    }


}