namespace API.Services;

using API.DTOs;
using API.Errors;
using API.Factories;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class LocationService : ILocationService
{
    private readonly IRepository<Location> _locations;
    private readonly IRepository<Warehouse> _warehouses;

    public LocationService(IRepository<Location> locations, IRepository<Warehouse> warehouses)
    {
        _locations = locations;
        _warehouses = warehouses;
    }

    public Result<LocationResponse> Create(LocationRequest request)
    {
        Location? withCode = _locations.FindFirst(l => l.Code == request.Code);
        if (withCode is not null)
        {
            return Result.Failure<LocationResponse>(new ConflictError($"Location with ID `{withCode.ID}` already uses code `{request.Code}`."));
        }

        Warehouse? found = _warehouses.FindFirst(w => w.ID == request.WarehouseID);
        if (found is null)
        {
            return Result.Failure<LocationResponse>(new NotFoundError($"No warehouse with ID `{request.WarehouseID}` was found."));
        }

        Location location = new Location
        {
            Warehouse = found,
            Code = request.Code,
            Name = request.Name,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        _locations.Add(location);

        _locations.SaveChanges();

        return LocationFactory.ToResponse(location);
    }

    public bool DeleteByID(Guid id)
    {
        throw new NotImplementedException();
    }

    public ICollection<LocationResponse> GetAll()
    {

        return [.. _locations.FindAll().Select(LocationFactory.ToResponse)];
    }

    public Maybe<LocationResponse> GetByID(Guid id)
    {
        Location? result = _locations.FindFirst(location => location.ID == id);
        return result is not null ? LocationFactory.ToResponse(result) : null;
    }

    public Result<LocationResponse> UpdateByID(Guid id, LocationRequest request)
    {
        throw new NotImplementedException();
    }
}
