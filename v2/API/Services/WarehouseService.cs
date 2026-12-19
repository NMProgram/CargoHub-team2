namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class WarehouseService : IWarehouseService
{

    private readonly IRepository<Warehouse> _repo;
    public WarehouseService(IRepository<Warehouse> repo)
    {
        _repo = repo;
    }

    public Result<WarehouseResponse> Create(WarehouseRequest request)
    {
        throw new NotImplementedException();
    }

    public bool DeleteByID(Guid id)
    {
        throw new NotImplementedException();
    }

    public ICollection<WarehouseResponse> GetAll()
    {

        return [.. _repo.FindAll(w => w.Address, w => w.Contact, w => w.Locations).Select(WarehouseFactory.ToResponse)];
    }

    public Maybe<WarehouseResponse> GetByID(Guid id)
    {
        Warehouse? result = _repo.FindFirst(warehouse => warehouse.ID == id, w => w.Address, w => w.Contact, w => w.Locations);
        return result is not null ? WarehouseFactory.ToResponse(result) : null;
    }

    public Result<WarehouseResponse> UpdateByID(Guid id, WarehouseRequest request)
    {
        throw new NotImplementedException();
    }
}
