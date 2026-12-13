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
        return HandleCollection(results);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetByID(int id)
    {
        ItemPackagingResponse? result = _packaging.GetByID(id);
        return result is null ? PackagingNotFound(id) : Ok(result);
    }

    [HttpGet("{id:int}/items")]
    public IActionResult GetItemsWithPackaging(int id)
    {
        ItemPackagingResponse? packaging = _packaging.GetByID(id);
        if (packaging is null)
        {
            return PackagingNotFound(id);
        }

        ICollection<ItemResponse> items = _items.GetByPackaging(id);
        return HandleCollection(items);
    }

    private NotFoundObjectResult PackagingNotFound(int id) => NotFound($"No packaging with ID {id} was found.");

    private IActionResult HandleCollection<T>(ICollection<T> collection)
    {
        return collection.Count == 0 ? NoContent() : Ok(collection);
    }
}