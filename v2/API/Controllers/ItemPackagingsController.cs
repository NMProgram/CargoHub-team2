namespace API.Controllers;

using API.DTOs;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Mvc;

[Route("api/packagings")]
public class ItemPackagingsController : APIController<ItemPackagingRequest, ItemPackagingResponse>
{
    private readonly IItemService _items;

    public ItemPackagingsController(IItemPackagingService packaging, IItemService items) : base(packaging)
    {
        _items = items;
    }

    /// <summary>
    /// Retrieves all items with a packaging type by ID.
    /// </summary>
    /// <param name="id">The ID of the packaging type to retrieve items from.</param>
    /// <returns>The items with the packaging type.</returns>
    /// <response code="200">Returns the items with the packaging type.</response>
    /// <response code="204">If no item has this packaging type.</response>
    /// <response code="404">If the packaging type was not found.</response>
    /// <response code="401">If the Authorize token is missing, invalid or expired.</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesErrorResponseType(typeof(Error))]
    [HttpGet("{id:Guid}/items")]
    public IActionResult GetItemsWithPackaging(Guid id)
    {
        IActionResult result = GetByID(id);
        if (result is NotFoundObjectResult)
        {
            return result;
        }

        ICollection<ItemResponse> items = _items.GetByPackaging(id);
        return ToResponse(items);
    }

    protected override Guid GetID(ItemPackagingResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No packaging with ID {id} was found.";
    }
}