namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

public class ItemAssortmentService : IItemAssortmentService
{
    private readonly IRepository<ItemAssortment> _repo;

    public ItemAssortmentService(IRepository<ItemAssortment> repo)
    {
        _repo = repo;
    }

    public ICollection<ItemAssortmentResponse> GetAll()
    {
        return _repo.FindAll().Select(ItemAssortmentFactory.ToResponse).ToArray();
    }

    public ItemAssortmentResponse? GetByID(int id)
    {
        ItemAssortment? assortment = _repo.FindFirst(ass => ass.ID == id);
        return assortment is null ? null : ItemAssortmentFactory.ToResponse(assortment);
    }
}