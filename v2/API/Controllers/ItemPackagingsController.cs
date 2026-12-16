namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[Route("api/packagings")]
public class ItemPackagingsController : APIController<ItemPackagingRequest, ItemPackagingResponse>
{
    private readonly IItemService _items;

    public ItemPackagingsController(IItemPackagingService packaging, IItemService items) : base(packaging)
    {
        _items = items;
    }

    [HttpGet("{id:int}/items")]
    public IActionResult GetItemsWithPackaging(int id)
    {
        IActionResult result = GetByID(id);
        if (result is NotFoundObjectResult)
        {
            return result;
        }

        ICollection<ItemResponse> items = _items.GetByPackaging(id);
        return ToResponse(items);
    }

    protected override int GetID(ItemPackagingResponse response)
    {
        throw new NotImplementedException();
    }

    protected override string GetNotFoundError(int id)
    {
        return $"No packaging with ID {id} was found.";
    }
}