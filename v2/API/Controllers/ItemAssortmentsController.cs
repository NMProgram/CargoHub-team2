namespace API.Controllers;

using API.DTOs;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Mvc;

[Route("api/assortments")]
public class ItemAssortmentsController : APIController<ItemAssortmentRequest, ItemAssortmentResponse>
{
    private readonly IItemService _items;

    public ItemAssortmentsController(IItemAssortmentService service, IItemService items) : base(service)
    {
        _items = items;
    }

    /// <summary>
    /// Retrieves all items with an assortment by ID.
    /// </summary>
    /// <param name="id">The ID of the assortment to retrieve items from.</param>
    /// <returns>The items with the assortment.</returns>
    /// <response code="200">Returns the items with the assortment.</response>
    /// <response code="204">If no item has this assortment.</response>
    /// <response code="404">If the assortment was not found.</response>
    /// <response code="401">If the Authorize token is missing, invalid or expired.</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesErrorResponseType(typeof(Error))]
    [HttpGet("{id:Guid}/items")]
    public IActionResult GetItemsWithAssortment(Guid id)
    {
        IActionResult result = GetByID(id);
        if (result is NotFoundObjectResult)
        {
            return result;
        }

        ICollection<ItemResponse> items = _items.GetByAssortment(id);
        return ToResponse(items);
    }

    protected override Guid GetID(ItemAssortmentResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No assortment with ID {id} was found.";
    }
}