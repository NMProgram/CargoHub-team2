namespace API.Controllers;

using API.DTOs;
using API.Services;

public class LocationsController : APIController<LocationRequest, LocationResponse>
{
    public LocationsController(ILocationService service) : base(service)
    {
    }

    protected override int GetID(LocationResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(int id)
    {
        return $"No location with ID {id} was found.";
    }
}