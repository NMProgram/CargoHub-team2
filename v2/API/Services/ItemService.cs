namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

public class ItemService : IItemService
{
    private readonly IRepository<Item> _items;
    private readonly IRepository<ItemAssortment> _assortments;

    public ItemService(IRepository<Item> items, IRepository<ItemAssortment> assortments)
    {
        _items = items;
        _assortments = assortments;
    }

    public ICollection<ItemResponse> GetAll()
    {
        return [.. _items.FindAll(i => i.Assortment).Select(ItemFactory.ToResponse)];
    }

    public ItemResponse? GetByID(int id)
    {
        Item? result = _items.FindFirst(item => item.ID == id, i => i.Assortment);
        return result is not null ? ItemFactory.ToResponse(result) : null;
    }

    public ICollection<ItemResponse> GetByAssortment(int assortmentID)
    {
        ICollection<Item> result = _items.FindMany(item => item.AssortmentID == assortmentID, i => i.Assortment);
        return result.Select(ItemFactory.ToResponse).ToArray();
    }
}
