namespace API.Controllers;

using API.DTOs;
using API.Monads;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[Route("api/preservations")]
public class ItemPreservationsController : APIController
{
    private readonly IItemPreservationService _preservations;
    private readonly IItemService _items;

    public ItemPreservationsController(IItemPreservationService preservations, IItemService items)
    {
        _preservations = preservations;
        _items = items;
    }

    public override IActionResult GetAll()
    {
        ICollection<ItemPreservationResponse> preservations = _preservations.GetAll();
        return ToResponse(preservations);
    }

    public override IActionResult GetByID(int id)
    {
        Maybe<ItemPreservationResponse> preservation = _preservations.GetByID(id);
        return ToResponse(preservation, $"No preservation method with ID {id} was found.");
    }

    [HttpGet("{id:int}/items")]
    public IActionResult GetItemsWithPreservation(int id)
    {
        IActionResult preservationResponse = GetByID(id);
        if (preservationResponse is NotFoundObjectResult)
        {
            return preservationResponse;
        }

        ICollection<ItemResponse> items = _items.GetByPreservation(id);
        return ToResponse(items);
    }
}
