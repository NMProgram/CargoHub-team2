using API.DTOs;
using API.Models;
using API.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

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
    public ActionResult<ItemResponse> GetAll()
    {
        ICollection<ItemResponse> items = _service.GetAll();
        return items.Count == 0 ? NoContent() : Ok(items);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Item> GetByID(int id)
    {
        Item? item = _service.GetByID(id);
        return item is null ? NotFound($"No item with ID {id} was found.") : Ok(item);
    }

    public ActionResult<ItemResponse> GetByID2(int id)
    {
        ItemResponse? item = _service.GetByID2(id);
        return item is null ? NotFound($"No item with ID {id} was found.") : Ok(item);
    }
}