namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

public class WarehouseService : IWarehouseService
{

    private readonly IRepository<Warehouse> _repo;
    public WarehouseService(IRepository<Warehouse> repo)
    {
        _repo = repo;
    }

    public ICollection<WarehouseResponse> GetAll()
    {

        return [.. _repo.FindAll(w => w.Address, w => w.Contact, w => w.Locations).Select(WarehouseFactory.ToResponse)];
    }

    public WarehouseResponse? GetByID(int id)
    {
        Warehouse? result = _repo.FindFirst(warehouse => warehouse.ID == id, w => w.Address, w => w.Contact, w => w.Locations);
        return result is not null ? WarehouseFactory.ToResponse(result) : null;
    }

}
