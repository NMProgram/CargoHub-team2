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

    public ICollection<Item> GetAll()
    {
        return _repo.FindAll();
    }

    public Item? GetByID(int id)
    {
        return _repo.FindFirst(item => item.ID == id);
    }
}
