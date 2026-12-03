namespace API.Controllers;

using Microsoft.AspNetCore.Mvc;
using API.DTOs;
using API.Services;

[ApiController]
[Route("api/[controller]")]
public class SupplierController : ControllerBase
{
    private readonly ISupplierService _service;

    public SupplierController(ISupplierService service)
    {
        _service = service;
    }

    [HttpGet("{id: int}")]
    public ActionResult<SupplierResponse>? GetByID(int id)
    {
        SupplierResponse? supplier = _service.GetByID(id);
        if(supplier == null) return NotFound($"No supplier with ID {id} was found.");
        return Ok(supplier);
    }

    [HttpGet]
    public ActionResult<ICollection<SupplierResponse>> GetAll()
    {
        ICollection<SupplierResponse> suppliers = _service.GetAll();
        if(suppliers.Count == 0) return NoContent();
        if(suppliers == null) return NotFound($"No suppliers found");
        return Ok(suppliers);

    }


}