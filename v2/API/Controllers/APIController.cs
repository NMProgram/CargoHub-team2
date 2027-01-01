namespace API.Controllers;

using API.Errors;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Base API controller class supporting all basic CRUD operations.
/// </summary>
/// <typeparam name="TRequest">The request DTO.</typeparam>
/// <typeparam name="TResponse">The response DTO.</typeparam>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public abstract class APIController<TRequest, TResponse> : ControllerBase
{
    /// <summary>
    /// The injected API service.
    /// </summary>
    protected readonly IAPIService<TRequest, TResponse> Service;

    /// <summary>
    /// Creates a new instance of the <see cref="APIController{TRequest, TResponse}"/> class.
    /// </summary>
    /// <param name="service">The API service to inject into the controller.</param>
    protected APIController(IAPIService<TRequest, TResponse> service)
    {
        Service = service;
    }

    /// <summary>
    /// Retrieves every resource found.
    /// </summary>
    /// <returns>Every resource found.</returns>
    /// <response code="200">Returns all resources found.</response>
    /// <response code="204">If no results were found.</response>
    /// <response code="401">If the Authorize token is missing, invalid or expired.</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [HttpGet]
    public virtual IActionResult GetAll()
    {
        ICollection<TResponse> results = Service.GetAll();
        return results.Count == 0 ? NoContent() : Ok(results);
    }

    /// <summary>
    /// Gets a resource by ID.
    /// </summary>
    /// <param name="id">The ID to find the resource by.</param>
    /// <returns>The found resource.</returns>
    /// <response code="200">Returns the resource with the specified ID.</response>
    /// <response code="404">If not found.</response>
    /// <response code="401">If the Authorize token is missing, invalid or expired.</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesErrorResponseType(typeof(Error))]
    [HttpGet("{id:Guid}")]
    public virtual IActionResult GetByID(Guid id)
    {
        Maybe<TResponse> found = Service.GetByID(id);
        return found.IsSome ? Ok(found.Value) : NotFound(GetNotFoundError(id));
    }

    /// <summary>
    /// Creates a new resource provided with a request body.
    /// </summary>
    /// <param name="request">The request to use for creating the resource.</param>
    /// <returns>The created resource.</returns>
    /// <response code="201">Returns the created resource.</response>
    /// <response code="401">If the Authorize token is missing, invalid or expired.</response>
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesErrorResponseType(typeof(Error))]
    [HttpPost]
    public virtual IActionResult Create(TRequest request)
    {
        IActionResult HandleError(Error err) => err switch
        {
            NotFoundError => NotFound(err),
            ConflictError => Conflict(err),
            _ => BadRequest(err),
        };

        Result<TResponse> result = Service.Create(request);
        return result.Match(
            success => CreatedAtAction(nameof(GetByID), new { id = GetID(success) }, success),
            failure: HandleError
        );
    }

    /// <summary>
    /// Creates or updates a resource by a given ID and request body.
    /// </summary>
    /// <param name="id">The ID of the resource to update.</param>
    /// <param name="request">The request to use for updating the resource.</param>
    /// <returns>The updated or created resource.</returns>
    /// <response code="200">Returns the updated resource.</response>
    /// <response code="201">Returns the created resource.</response>
    /// <response code="401">If the Authorize token is missing, invalid or expired.</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesErrorResponseType(typeof(Error))]
    [HttpPut("{id:Guid}")]
    public virtual IActionResult Update(Guid id, TRequest request)
    {
        IActionResult HandleError(Error err) => err switch
        {
            NotFoundError => Create(request),
            ConflictError => Conflict(err),
            _ => BadRequest(err),
        };

        Result<TResponse> result = Service.UpdateByID(id, request);
        return result.Match(success => Ok(success), failure: HandleError);
    }

    /// <summary>
    /// Deletes a resource by a given ID.
    /// </summary>
    /// <param name="id">The ID of the resource to delete.</param>
    /// <returns>No Content.</returns>
    /// <response code="204">If the resource was deleted.</response>
    /// <response code="404">If not found.</response>
    /// <response code="401">If the Authorize token is missing, invalid or expired.</response>
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesErrorResponseType(typeof(Error))]
    [HttpDelete("{id:Guid}")]
    public virtual IActionResult DeleteByID(Guid id)
    {
        bool deleted = Service.DeleteByID(id);
        return deleted ? NoContent() : NotFound(new NotFoundError(GetNotFoundError(id)));
    }

    /// <summary>
    /// Gets an ID from a <typeparamref name="TResponse"/>.
    /// </summary>
    /// <param name="response">The response to get the ID from.</param>
    /// <returns>The ID of the <typeparamref name="TResponse"/>.</returns>
    protected abstract Guid GetID(TResponse response);

    /// <summary>
    /// Gets the error message for a <see cref="NotFoundObjectResult"/>.
    /// </summary>
    /// <param name="id">The ID to use as reference in the message.</param>
    /// <returns>The error message used in a 404 Not Found response.</returns>
    protected abstract string GetNotFoundError(Guid id);

    /// <summary>
    /// Converts a generic collection to an HTTP response.
    /// </summary>
    /// <typeparam name="T">The generic type of the collection.</typeparam>
    /// <param name="collection">The collection to convert.</param>
    /// <returns>
    /// 204 No Content if the collection is empty,
    /// 200 OK otherwise.
    /// </returns>
    protected IActionResult ToResponse<T>(ICollection<T> collection)
        => collection.Count == 0 ? NoContent() : Ok(collection);

    /// <summary>
    /// Converts a generic <see cref="Maybe{T}"/> to an HTTP response.
    /// </summary>
    /// <typeparam name="T">The generic type of the <see cref="Maybe{T}"/>.</typeparam>
    /// <param name="id">The ID used as reference in a 404 Not Found response.</param>
    /// <param name="maybe">The optional generic value.</param>
    /// <returns>
    /// 200 OK if the optional value exists,
    /// 404 Not Found otherwise.
    /// </returns>
    protected IActionResult ToResponse<T>(Guid id, Maybe<T> maybe) => maybe.Match<IActionResult>(
        some => Ok(some),
        () => NotFound(GetNotFoundError(id))
    );
}