namespace API.Controllers;

using API.DTOs;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Mvc;

public class SuppliersController : APIController<SupplierRequest, SupplierResponse>
{
    public SuppliersController(ISupplierService service) : base(service)
    {
    }

    protected override int GetID(SupplierResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(int id)
    {
        return $"No supplier with ID {id} was found.";
    }

    [HttpGet("{id:int}/items")]
    public IActionResult GetAllSupplierItems(int id)
    {
        Maybe<SupplierResponse> supplier = Service.GetByID(id);
        return supplier.Match<IActionResult>(some => some.Items.Count == 0 ? NoContent() : Ok(some.Items), () => NotFound(GetNotFoundError(id)));
    }
}