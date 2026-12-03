using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

namespace API.Services;

public class ItemService : IItemService
{
    private readonly IRepository<Item> _repo;

    public ItemService(IRepository<Item> repo)
    {
        _repo = repo;
    }

    public ICollection<ItemResponse> GetAll()
    {
        return _repo.FindAll().Select(ItemFactory.ToResponse).ToArray();
    }

    public ItemResponse? GetByID(int id)
    {
        Item? result = _repo.FindFirst(item => item.ID == id);
        return result is not null ? ItemFactory.ToResponse(result) : null;
    }
}
