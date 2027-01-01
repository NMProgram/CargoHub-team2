namespace API.Controllers;

using API.DTOs;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Mvc;

[Route("api/preservations")]
public class ItemPreservationsController : APIController<ItemPreservationRequest, ItemPreservationResponse>
{
    private readonly IItemService _items;

    public ItemPreservationsController(IItemPreservationService preservations, IItemService items) : base(preservations)
    {
        _items = items;
    }

    /// <summary>
    /// Retrieves all items with a preservation method by ID.
    /// </summary>
    /// <param name="id">The ID of the preservation method to retrieve items from.</param>
    /// <returns>The items with the preservation method.</returns>
    /// <response code="200">Returns the items with the preservation method.</response>
    /// <response code="204">If no item has this preservation method.</response>
    /// <response code="404">If the preservation method was not found.</response>
    /// <response code="401">If the Authorize token is missing, invalid or expired.</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesErrorResponseType(typeof(Error))]
    [HttpGet("{id:Guid}/items")]
    public IActionResult GetItemsWithPreservation(Guid id)
    {
        IActionResult result = GetByID(id);
        if (result is NotFoundObjectResult)
        {
            return result;
        }

        ICollection<ItemResponse> items = _items.GetByPreservation(id);
        return ToResponse(items);
    }

    protected override Guid GetID(ItemPreservationResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No preservation method with ID {id} was found.";
    }
}
