namespace API.Controllers;

using API.DTOs;
using API.Services;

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
}