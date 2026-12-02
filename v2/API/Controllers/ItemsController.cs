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
    public ActionResult<Item> GetAll()
    {
        ICollection<Item> items = _service.GetAll();
        return items.Count == 0 ? NoContent() : Ok(items);
    }


}