namespace API.Controllers;

using API.DTOs;
using API.Services;

public class LocationsController : APIController<LocationRequest, LocationResponse>
{
    public LocationsController(ILocationService service) : base(service)
    {
    }

    protected override Guid GetID(LocationResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No location with ID {id} was found.";
    }
}