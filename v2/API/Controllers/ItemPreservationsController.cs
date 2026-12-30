namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/preservations")]
public class ItemPreservationsController : APIController<ItemPreservationRequest, ItemPreservationResponse>
{
    private readonly IItemService _items;

    public ItemPreservationsController(IItemPreservationService preservations, IItemService items) : base(preservations)
    {
        _items = items;
    }

    [HttpGet("{id:Guid}/items")]
    public IActionResult GetItemsWithPreservation(Guid id)
    {
        IActionResult result = GetByID(id);
        if (result is NotFoundObjectResult)
        {
            return result;
        }

        ICollection<ItemResponse> items = _items.GetByPreservation(id);
        return ToResponse(items);
    }

    protected override Guid GetID(ItemPreservationResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No preservation method with ID {id} was found.";
    }
}
