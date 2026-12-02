using API.Models;
using API.Repositories;

namespace API.Services;

public class ItemService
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
}