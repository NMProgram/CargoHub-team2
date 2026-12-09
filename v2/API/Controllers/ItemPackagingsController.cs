namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/[controller]")]
public class ItemPackagingsController : ControllerBase
{
    private readonly IItemPackagingService _service;

    public ItemPackagingsController(IItemPackagingService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        ICollection<ItemPackagingResponse> results = _service.GetAll();
        return results.Count == 0 ? NoContent() : Ok(results);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetByID(int id)
    {
        ItemPackagingResponse? result = _service.GetByID(id);
        return result is null ? NotFound($"No packaging with ID {id} was found.") : Ok(result);
    }
}