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

    protected override Guid GetID(SupplierResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No supplier with ID {id} was found.";
    }

    [HttpGet("{id:Guid}/items")]
    public IActionResult GetAllSupplierItems(Guid id)
    {
        Maybe<SupplierResponse> supplier = Service.GetByID(id);
        return supplier.Match<IActionResult>(some => ToResponse(some.Items), () => NotFound(GetNotFoundError(id)));
    }
}