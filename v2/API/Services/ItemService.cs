namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

public class ItemService : IItemService
{
    private readonly IRepository<Item> _repo;

    public ItemService(IRepository<Item> repo)
    {
        _repo = repo;
    }

    public ICollection<ItemResponse> GetAll()
    {
        return [.. _repo.FindAll(i => i.Assortment).Select(ItemFactory.ToResponse)];
    }

    public ItemResponse? GetByID(int id)
    {
        Item? result = _repo.FindFirst(item => item.ID == id, i => i.Assortment);
        return result is not null ? ItemFactory.ToResponse(result) : null;
    }
}
