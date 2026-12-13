namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/packagings")]
public class ItemPackagingsController : ControllerBase
{
    private readonly IItemPackagingService _packaging;
    private readonly IItemService _items;

    public ItemPackagingsController(IItemPackagingService packaging, IItemService items)
    {
        _packaging = packaging;
        _items = items;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        ICollection<ItemPackagingResponse> results = _packaging.GetAll();
        return results.Count == 0 ? NoContent() : Ok(results);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetByID(int id)
    {
        ItemPackagingResponse? result = _packaging.GetByID(id);
        return result is null ? NotFound($"No packaging with ID {id} was found.") : Ok(result);
    }
}