namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/assortments")]
public class ItemAssortmentsController : ControllerBase
{
    private readonly IItemAssortmentService _assortments;
    private readonly IItemService _items;

    public ItemAssortmentsController(IItemAssortmentService service, IItemService items)
    {
        _assortments = service;
        _items = items;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        ICollection<ItemAssortmentResponse> assortments = _assortments.GetAll();
        return assortments.Count == 0 ? NoContent() : Ok(assortments);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetByID(int id)
    {
        ItemAssortmentResponse? assortment = _assortments.GetByID(id);
        return assortment is null ? NotFound($"No assortment with ID {id} was found.") : Ok(assortment);
    }

    [HttpGet("{id:int}/items")]
    public IActionResult GetItemsWithAssortment(int id)
    {
        ItemAssortmentResponse? assortment = _assortments.GetByID(id);
        if (assortment is null)
        {
            return NotFound($"No assortment with ID {id} was found.");
        }

        ICollection<ItemResponse> items = _items.GetByAssortment(id);
        return items.Count == 0 ? NoContent() : Ok(items);
    }
}