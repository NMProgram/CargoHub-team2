namespace API.Controllers;

using API.Services;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

public interface IItemPreservationsController
{
    IActionResult GetAll();
    IActionResult GetByID(int id);
}

public class ItemPreservationsController : ControllerBase, IItemPreservationsController
{
    private readonly IItemPreservationService _service;

    public ItemPreservationsController(IItemPreservationService service)
    {
        _service = service;
    }

    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    public IActionResult GetByID(int id)
    {
        throw new NotImplementedException();
    }
}