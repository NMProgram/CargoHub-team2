namespace API.Controllers;

using API.DTOs;
using API.Monads;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[Route("api/packagings")]
public class ItemPackagingsController : ItemCategoryController
{
    private readonly IItemPackagingService _packaging;
    private readonly IItemService _items;

    public ItemPackagingsController(IItemPackagingService packaging, IItemService items)
    {
        _packaging = packaging;
        _items = items;
    }

    public override IActionResult GetAll()
    {
        ICollection<ItemPackagingResponse> results = _packaging.GetAll();
        return ToResponse(results);
    }

    public override IActionResult GetByID(int id)
    {
        Maybe<ItemPackagingResponse> result = _packaging.GetByID(id);
        return ToResponse(result, $"No packaging with ID {id} was found.");
    }

    protected override ICollection<ItemResponse> FetchItems(int id)
    {
        return _items.GetByPackaging(id);
    }
}