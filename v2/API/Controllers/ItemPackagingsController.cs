namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[ApiController]
public class ItemPackagingsController : ControllerBase
{
    private readonly IItemPackagingService _service;

    public ItemPackagingsController(IItemPackagingService service)
    {
        _service = service;
    }

    public ActionResult<ICollection<ItemPackagingResponse>> GetAll()
    {
        return Ok(_service.GetAll());
    }
}