namespace API.Controllers;

using API.DTOs;
using API.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class LocationsController : APIController<LocationRequest, LocationResponse>
{
    public LocationsController(ILocationService service) : base(service)
    {
    }

    /// <inheritdoc/>
    /// <response code="400">If the request body is malformed.</response>
    /// <response code="404">If the warehouse was not found.</response>
    /// <response code="409">If the location code already exists.</response>
    /// <response code="403">If the user is not a facility manager.</response>
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize(Roles = "Facility Manager")]
    public override IActionResult Create(LocationRequest request)
    {
        return base.Create(request);
    }

    /// <inheritdoc/>
    /// <response code="400">If the request body is malformed.</response>
    /// <response code="404">If the warehouse was not found.</response>
    /// <response code="409">If the location code already exists.</response>
    /// <response code="403">If the user is not a facility manager.</response>
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize(Roles = "Facility Manager")]
    public override IActionResult Update(Guid id, LocationRequest request)
    {
        return base.Update(id, request);
    }

    /// <inheritdoc />
    /// <response code="403">If the user is not a facility manager.</response>
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize(Roles = "Facility Manager")]
    public override IActionResult DeleteByID(Guid id)
    {
        return base.DeleteByID(id);
    }

    protected override Guid GetID(LocationResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No location with ID {id} was found.";
    }
}