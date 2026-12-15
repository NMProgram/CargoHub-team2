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
        ICollection<Supplier> result = _repo.FindAll(s => s.Items);
        ICollection<SupplierResponse> convertedResult = result.Select(SupplierFactory.ToResponse).ToArray();
        return convertedResult;
    }

    public SupplierResponse? GetByID(int id)
    {
        Supplier? result = _repo.FindFirst(supplier => supplier.ID == id, s => s.Items);
        if (result is null) return null;
        return SupplierFactory.ToResponse(result);
    }

    

}