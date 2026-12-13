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
    public IActionResult GetAll()
    {
        ICollection<ItemResponse> items = _service.GetAll();
        return items.Count == 0 ? NoContent() : Ok(items);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetByID(int id)
    {
        ItemResponse? item = _service.GetByID(id);
        return item is null ? NotFound($"No item with ID {id} was found.") : Ok(item);
    }

    [HttpGet("assortments/{assortmentID:int}")]
    public IActionResult GetByAssortment(int assortmentID)
    {
        ICollection<ItemResponse> results = _service.GetByAssortment(assortmentID);
        return results.Count == 0 ? NoContent() : Ok(results);
    }
}