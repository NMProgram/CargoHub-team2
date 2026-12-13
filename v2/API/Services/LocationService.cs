namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

public class LocationService : ILocationService
{

    private readonly IRepository<Location> _repo;
    public LocationService(IRepository<Location> repo)
    {
        _repo = repo;
    }

    public ICollection<LocationResponse> GetAll()
    {

        return [.. _repo.FindAll().Select(LocationFactory.ToResponse)];
    }

    public LocationResponse? GetByID(int id)
    {
        Location? result = _repo.FindFirst(location => location.ID == id);
        return result is not null ? LocationFactory.ToResponse(result) : null;
    }

}
