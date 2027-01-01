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
        return Validate(request, (warehouse) =>
        {
            Location location = new Location
            {
                Warehouse = warehouse,
                Code = request.Code,
                Name = request.Name,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            _locations.Add(location);

            _locations.SaveChanges();

            return location;
        });
    }

    public bool DeleteByID(Guid id)
    {
        Location? found = _locations.FindFirst(l => l.ID == id);
        if (found is null)
        {
            return false;
        }

        _locations.Delete(found);
        _locations.SaveChanges();
        return true;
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
        Location? found = _locations.FindFirst(l => l.ID == id);
        if (found is null)
        {
            return Result.Failure<LocationResponse>(new NotFoundError($"No Location with ID `{id}` was found."));
        }

        return Validate(request, (warehouse) =>
        {
            found.Name = request.Name;
            found.Code = request.Code;
            found.Warehouse = warehouse;
            found.UpdatedAt = DateTimeOffset.UtcNow;

            _locations.SaveChanges();

            return found;
        });
    }

    private Result<LocationResponse> Validate(LocationRequest request, Func<Warehouse, Location> onSuccess)
    {
        Location? withCode = _locations.FindFirst(l => l.Code == request.Code);
        if (withCode is not null)
        {
            return Result.Failure<LocationResponse>(new ConflictError($"Location `{withCode.Name}` already uses code `{request.Code}`."));
        }

        Warehouse? warehouse = _warehouses.FindFirst(w => w.ID == request.WarehouseID);
        if (warehouse is null)
        {
            return Result.Failure<LocationResponse>(new NotFoundError($"No warehouse with ID `{request.WarehouseID}` was found."));
        }

        return Result.Success(LocationFactory.ToResponse(onSuccess(warehouse)));
    }
}
