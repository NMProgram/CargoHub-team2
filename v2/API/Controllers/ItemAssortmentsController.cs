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

    [HttpGet("{id:Guid}/items")]
    public IActionResult GetItemsWithAssortment(Guid id)
    {
        IActionResult result = GetByID(id);
        if (result is NotFoundObjectResult)
        {
            return result;
        }

        ICollection<ItemResponse> items = _items.GetByAssortment(id);
        return ToResponse(items);
    }

    protected override Guid GetID(ItemAssortmentResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No assortment with ID {id} was found.";
    }
}