namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class ItemAssortmentService : IItemAssortmentService
{
    private readonly IRepository<ItemAssortment> _repo;

    public ItemAssortmentService(IRepository<ItemAssortment> repo)
    {
        _repo = repo;
    }

    public Result<ItemAssortmentResponse> Create(ItemAssortmentRequest request)
    {
        throw new NotImplementedException();
    }

    public bool DeleteByID(int id)
    {
        throw new NotImplementedException();
    }

    public ICollection<ItemAssortmentResponse> GetAll()
    {
        return [.. _repo.FindAll().Select(ItemAssortmentFactory.ToResponse)];
    }

    public Maybe<ItemAssortmentResponse> GetByID(int id)
    {
        ItemAssortment? assortment = _repo.FindFirst(ass => ass.ID == id);
        return assortment is null ? null : ItemAssortmentFactory.ToResponse(assortment);
    }

    public Result<ItemAssortmentResponse> UpdateByID(int id, ItemAssortmentRequest request)
    {
        throw new NotImplementedException();
    }
}