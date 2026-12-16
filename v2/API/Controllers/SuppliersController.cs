namespace API.Controllers;

using API.DTOs;
using API.Services;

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
}