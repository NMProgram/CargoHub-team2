namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class SupplierService : ISupplierService
{
    private readonly IRepository<Supplier> _repo;

    public SupplierService(IRepository<Supplier> repo)
    {
        _repo = repo;
    }

    public Result<SupplierResponse> Create(SupplierRequest request)
    {
        throw new NotImplementedException();
    }

    public bool DeleteByID(Guid id)
    {
        throw new NotImplementedException();
    }

    public ICollection<SupplierResponse> GetAll()
    {
        ICollection<Supplier> result = _repo.FindAll();
        ICollection<SupplierResponse> convertedResult = result.Select(s => SupplierFactory.ToResponse(s)).ToArray();
        return convertedResult;
    }

    public Maybe<SupplierResponse> GetByID(Guid id)
    {
        Supplier? result = _repo.FindFirst(s => s.ID == id);
        if (result is null) return null;
        return SupplierFactory.ToResponse(result);
    }

    public Result<SupplierResponse> UpdateByID(Guid id, SupplierRequest request)
    {
        throw new NotImplementedException();
    }
}