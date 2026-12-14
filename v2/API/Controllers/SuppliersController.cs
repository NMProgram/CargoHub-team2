namespace API.Controllers;

using API.DTOs;
using API.Monads;
using API.Services;

using Microsoft.AspNetCore.Mvc;

public class SuppliersController : APIController
{
    private readonly ISupplierService _service;

    public SuppliersController(ISupplierService service)
    {
        _service = service;
    }

    public override IActionResult GetAll()
    {
        ICollection<SupplierResponse> suppliers = _service.GetAll();
        return ToResponse(suppliers);
    }

    public override IActionResult GetByID(int id)
    {
        Maybe<SupplierResponse> supplier = _service.GetByID(id);
        return ToResponse(supplier, $"No supplier with ID {id} was found.");
    }
}