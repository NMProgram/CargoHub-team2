namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/assortments")]
public class ItemAssortmentsController : ControllerBase
{
    private readonly IItemAssortmentService _service;

    public ItemAssortmentsController(IItemAssortmentService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        ICollection<ItemAssortmentResponse> assortments = _service.GetAll();
        return assortments.Count == 0 ? NoContent() : Ok(assortments);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetByID(int id)
    {
        ItemAssortmentResponse? assortment = _service.GetByID(id);
        return assortment is null ? NotFound($"No assortment with ID {id} was found.") : Ok(assortment);
    }
}