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

    public ActionResult<ICollection<ItemPackagingResponse>> GetAll()
    {
        ICollection<ItemPackagingResponse> results = _service.GetAll();
        return results.Count == 0 ? NoContent() : Ok(results);
    }
}