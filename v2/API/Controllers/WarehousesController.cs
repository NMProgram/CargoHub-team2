namespace API.Controllers;

using API.DTOs;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class WarehousesController : APIController<WarehouseRequest, WarehouseResponse>
{
    public WarehousesController(IWarehouseService service) : base(service)
    {
    }

    /// <inheritdoc/>
    /// <response code="400">
    /// If: the request body is malformed
    /// Or: the address is not found
    /// Or: the contact is not found
    /// </response>
    /// <response code="409">
    /// If: the warehouse code already exists
    /// Or: the address is already in use
    /// </response>
    /// <response code="403">If the user is not a facility manager.</response>
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize(Roles = "Facility Manager")]
    public override IActionResult Create(WarehouseRequest request)
    {
        return base.Create(request);
    }

    /// <inheritdoc/>
    /// <response code="400">
    /// If: the request body is malformed
    /// Or: the address is not found
    /// Or: the contact is not found
    /// </response>
    /// <response code="409">
    /// If: the warehouse code already exists
    /// Or: the address is already in use
    /// </response>
    /// <response code="403">If the user is not a facility manager.</response>
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize(Roles = "Facility Manager")]
    public override IActionResult Update(Guid id, WarehouseRequest request)
    {
        return base.Update(id, request);
    }


    /// <inheritdoc/>
    /// <response code="403">If the user is not a facility manager.</response>
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize(Roles = "Facility Manager")]
    public override IActionResult DeleteByID(Guid id)
    {
        return base.DeleteByID(id);
    }

    /// <summary>
    /// Retrieves all locations of a given warehouse by ID.
    /// </summary>
    /// <param name="id">The ID of the warehouse to retrieve locations from.</param>
    /// <returns>The locations of the warehouse.</returns>
    /// <response code="200">Returns the locations of the warehouse.</response>
    /// <response code="204">If the warehouse has no locations.</response>
    /// <response code="404">If the warehouse was not found.</response>
    /// <response code="401">If the Authorize token is missing, invalid or expired.</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesErrorResponseType(typeof(Error))]
    [HttpGet("{id:Guid}/locations")]
    public IActionResult GetLocations(Guid id)
    {
        Maybe<WarehouseResponse> result = Service.GetByID(id);
        return result.Match<IActionResult>(
            some => some.Locations.Count == 0 ? NoContent() : Ok(some.Locations),
            () => NotFound(GetNotFoundError(id))
        );
    }

    protected override Guid GetID(WarehouseResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No warehouse with ID {id} was found.";
    }
}