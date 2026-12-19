namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class ItemService : IItemService
{
    private readonly IRepository<Item> _repo;

    public ItemService(IRepository<Item> repo)
    {
        _repo = repo;
    }

    public ICollection<ItemResponse> GetAll()
    {
        return [.. _repo.FindAll(i => i.Assortment, i => i.Packaging, i => i.Preservation).Select(ItemFactory.ToResponse)];
    }

    public Maybe<ItemResponse> GetByID(Guid id)
    {
        Item? result = _repo.FindFirst(item => item.ID == id, i => i.Assortment, i => i.Packaging, i => i.Preservation);
        return result is not null ? ItemFactory.ToResponse(result) : null;
    }

    public ICollection<ItemResponse> GetByAssortment(Guid assortmentID)
    {
        ICollection<Item> result = _repo.FindMany(item => item.AssortmentID == assortmentID, i => i.Assortment, i => i.Packaging, i => i.Preservation);
        return [.. result.Select(ItemFactory.ToResponse)];
    }

    public ICollection<ItemResponse> GetByPackaging(Guid packagingID)
    {
        ICollection<Item> result = _repo.FindMany(item => item.PackagingID == packagingID, i => i.Assortment, i => i.Packaging, i => i.Preservation);
        return [.. result.Select(ItemFactory.ToResponse)];
    }

    public ICollection<ItemResponse> GetByPreservation(Guid preservationID)
    {
        ICollection<Item> result = _repo.FindMany(item => item.PreservationID == preservationID,
            i => i.Assortment, i => i.Packaging, i => i.Preservation);
        return [.. result.Select(ItemFactory.ToResponse)];
    }

    public Result<ItemResponse> Create(ItemRequest request)
    {
        throw new NotImplementedException();
    }

    public Result<ItemResponse> UpdateByID(Guid id, ItemRequest request)
    {
        throw new NotImplementedException();
    }

    public bool DeleteByID(Guid id)
    {
        throw new NotImplementedException();
    }
}
