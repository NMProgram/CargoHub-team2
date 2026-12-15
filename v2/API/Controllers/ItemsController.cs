namespace API.Controllers;

using API.DTOs;
using API.Monads;
using API.Services;

using Microsoft.AspNetCore.Mvc;

public class ItemsController : APIController
{
    private readonly IItemService _service;

    public ItemsController(IItemService service)
    {
        _service = service;
    }

    public override IActionResult GetAll()
    {
        ICollection<ItemResponse> items = _service.GetAll();
        return ToResponse(items);
    }

    public override IActionResult GetByID(int id)
    {
        Maybe<ItemResponse> item = _service.GetByID(id);
        return ToResponse(item, $"No item with ID {id} was found.");
    }
}