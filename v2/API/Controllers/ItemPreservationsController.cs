namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

public class ItemPreservationsController : ControllerBase
{
    private readonly IItemPreservationService _service;

    public ItemPreservationsController(IItemPreservationService service)
    {
        _service = service;
    }

    public IActionResult GetAll()
    {
        ICollection<ItemPreservationResponse> preservations = _service.GetAll();
        return preservations.Count == 0 ? NoContent() : Ok(preservations);
    }

    public IActionResult GetByID(int id)
    {
        ItemPreservationResponse? preservation = _service.GetByID(id);
        return preservation is null ? NotFound($"No preservation method with ID {id} was found.") : Ok(preservation);
    }
}