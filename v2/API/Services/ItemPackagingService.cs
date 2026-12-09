namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

public class ItemPackagingService : IItemPackagingService
{
    private readonly IRepository<ItemPackaging> _repo;

    public ItemPackagingService(IRepository<ItemPackaging> repo)
    {
        _repo = repo;
    }

    public ICollection<ItemPackagingResponse> GetAll()
    {
        return _repo.FindAll().Select(ItemPackagingFactory.ToResponse).ToArray();
    }

    public ItemPackaging? GetByID(int id)
    {
        return _repo.FindFirst(p => p.ID == id);
    }
}
