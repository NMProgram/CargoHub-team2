namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

public class SupplierService : ISupplierService
{
    private readonly IRepository<Supplier> _repo;

    public SupplierService(IRepository<Supplier> repo)
    {
        _repo = repo;
    }

    public ICollection<SupplierResponse> GetAll()
    {
        ICollection<Supplier> result = _repo.FindAll();
        ICollection<SupplierResponse> convertedResult = result.Select(s => SupplierFactory.ToResponse(s)).ToArray();
        return convertedResult;
    }

    public SupplierResponse? GetByID(int id)
    {
        Supplier? result = _repo.FindFirst(s => s.ID == id);
        if (result is null) return null;
        return SupplierFactory.ToResponse(result);
    }

    public ICollection<ItemResponse> GetAllSupplierItems(int id)
    {
        SupplierResponse? supplier = GetByID(id);
        if(supplier is null) return [];
        ICollection<Item> result = supplier.Items;
        return result.Select(ItemFactory.ToResponse).ToArray();

    }

}