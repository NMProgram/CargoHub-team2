namespace API.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public abstract class APIController : ControllerBase
{
    [HttpGet]
    public abstract IActionResult GetAll();

    [HttpGet("{id:int}")]
    public abstract IActionResult GetByID(int id);

    protected IActionResult ToResponse<T>(ICollection<T> collection)
        => collection.Count == 0 ? NoContent() : Ok(collection);
    
    protected IActionResult ToResponse<T>(T? value, string notFoundErr)
        => value is null ? NotFound(notFoundErr) : Ok(value);
}
