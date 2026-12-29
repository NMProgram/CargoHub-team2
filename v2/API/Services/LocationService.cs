namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class LocationService : ILocationService
{

    private readonly IRepository<Location> _repo;
    public LocationService(IRepository<Location> repo)
    {
        _repo = repo;
    }

    public Result<LocationResponse> Create(LocationRequest request)
    {
        throw new NotImplementedException();
    }

    public bool DeleteByID(Guid id)
    {
        throw new NotImplementedException();
    }

    public ICollection<LocationResponse> GetAll()
    {

        return [.. _repo.FindAll().Select(LocationFactory.ToResponse)];
    }

    public Maybe<LocationResponse> GetByID(Guid id)
    {
        Location? result = _repo.FindFirst(location => location.ID == id);
        return result is not null ? LocationFactory.ToResponse(result) : null;
    }

    public Result<LocationResponse> UpdateByID(Guid id, LocationRequest request)
    {
        throw new NotImplementedException();
    }
}
