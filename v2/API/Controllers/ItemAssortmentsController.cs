namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[Route("api/assortments")]
public class ItemAssortmentsController : APIController<ItemAssortmentRequest, ItemAssortmentResponse>
{
    private readonly IItemService _items;

    public ItemAssortmentsController(IItemAssortmentService service, IItemService items) : base(service)
    {
        _items = items;
    }

    [HttpGet("{id:int}/items")]
    public IActionResult GetItemsWithAssortment(int id)
    {
        IActionResult result = GetByID(id);
        if (result is NotFoundObjectResult)
        {
            return result;
        }

        ICollection<ItemResponse> items = _items.GetByAssortment(id);
        return ToResponse(items);
    }

    protected override int GetID(ItemAssortmentResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(int id)
    {
        return $"No assortment with ID {id} was found.";
    }
}