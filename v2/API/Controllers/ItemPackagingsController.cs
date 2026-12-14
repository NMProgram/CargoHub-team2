namespace API.Controllers;

using API.DTOs;
using API.Services;
using API.Monads;

using Microsoft.AspNetCore.Mvc;

[Route("api/packagings")]
public class ItemPackagingsController : APIController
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

    [HttpGet("{id:int}/items")]
    public IActionResult GetItemsWithPackaging(int id)
    {
        IActionResult packagingResponse = GetByID(id);
        if (packagingResponse is NotFoundObjectResult)
        {
            return packagingResponse;
        }

        ICollection<ItemResponse> items = _items.GetByPackaging(id);
        return ToResponse(items);
    }
}