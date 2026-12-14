namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/preservations")]
public class ItemPreservationsController : ControllerBase
{
    private readonly IItemPreservationService _preservations;
    private readonly IItemService _items;

    public ItemPreservationsController(IItemPreservationService preservations, IItemService items)
    {
        _preservations = preservations;
        _items = items;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        ICollection<ItemPreservationResponse> preservations = _preservations.GetAll();
        return preservations.Count == 0 ? NoContent() : Ok(preservations);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetByID(int id)
    {
        ItemPreservationResponse? preservation = _preservations.GetByID(id);
        return preservation is null ? NotFound($"No preservation method with ID {id} was found.") : Ok(preservation);
    }

    [HttpGet("{id:int}/items")]
    public IActionResult GetItemsWithPreservation(int id)
    {
        ItemPreservationResponse? preservation = _preservations.GetByID(id);
        if (preservation is null)
        {
            return NotFound($"No preservation method with ID {id} was found.");
        }

        ICollection<ItemResponse> items = _items.GetByPreservation(id);
        return items.Count == 0 ? NoContent() : Ok(items);
    }
}
