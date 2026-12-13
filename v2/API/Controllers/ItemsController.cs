namespace API.Controllers;

using API.DTOs;
using API.Models;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly IItemService _service;

    public ItemsController(IItemService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] int? assortmentID = null)
    {
        ICollection<ItemResponse> items = assortmentID is null 
            ? _service.GetAll()
            : _service.GetByAssortment(assortmentID.Value);

        return items.Count == 0 ? NoContent() : Ok(items);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetByID(int id)
    {
        ItemResponse? item = _service.GetByID(id);
        return item is null ? NotFound($"No item with ID {id} was found.") : Ok(item);
    }
}