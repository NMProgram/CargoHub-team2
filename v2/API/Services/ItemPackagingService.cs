namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class ItemPackagingService : IItemPackagingService
{
    private readonly IRepository<ItemPackaging> _repo;

    public ItemPackagingService(IRepository<ItemPackaging> repo)
    {
        _repo = repo;
    }

    public Result<ItemPackagingResponse> Create(ItemPackagingRequest request)
    {
        throw new NotImplementedException();
    }

    public bool DeleteByID(Guid id)
    {
        throw new NotImplementedException();
    }

    public ICollection<ItemPackagingResponse> GetAll()
    {
        return [.. _repo.FindAll().Select(ItemPackagingFactory.ToResponse)];
    }

    public Maybe<ItemPackagingResponse> GetByID(Guid id)
    {
        ItemPackaging? packaging = _repo.FindFirst(p => p.ID == id);
        return packaging is null ? null : ItemPackagingFactory.ToResponse(packaging);
    }

    public Result<ItemPackagingResponse> UpdateByID(Guid id, ItemPackagingRequest request)
    {
        throw new NotImplementedException();
    }
}
