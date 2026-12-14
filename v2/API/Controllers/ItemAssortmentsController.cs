namespace API.Controllers;

using API.DTOs;
using API.Monads;
using API.Services;

using Microsoft.AspNetCore.Mvc;

[Route("api/assortments")]
public class ItemAssortmentsController : APIController
{
    private readonly IItemAssortmentService _assortments;
    private readonly IItemService _items;

    public ItemAssortmentsController(IItemAssortmentService service, IItemService items)
    {
        _assortments = service;
        _items = items;
    }

    public override IActionResult GetAll()
    {
        ICollection<ItemAssortmentResponse> assortments = _assortments.GetAll();
        return ToResponse(assortments);
    }

    public override IActionResult GetByID(int id)
    {
        Maybe<ItemAssortmentResponse> assortment = _assortments.GetByID(id);
        return ToResponse(assortment, $"No assortment with ID {id} was found.");
    }

    [HttpGet("{id:int}/items")]
    public IActionResult GetItemsWithAssortment(int id)
    {
        IActionResult assortmentResponse = GetByID(id);
        if (assortmentResponse is NotFoundObjectResult)
        {
            return assortmentResponse;
        }

        ICollection<ItemResponse> items = _items.GetByAssortment(id);
        return ToResponse(items);
    }
}