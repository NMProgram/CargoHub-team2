namespace API.Controllers;

using API.Errors;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public abstract class APIController<TRequest, TResponse> : ControllerBase
{
    protected readonly IAPIService<TRequest, TResponse> Service;

    protected APIController(IAPIService<TRequest, TResponse> service)
    {
        Service = service;
    }

    [HttpGet]
    public virtual IActionResult GetAll()
    {
        ICollection<TResponse> results = Service.GetAll();
        return results.Count == 0 ? NoContent() : Ok(results);
    }

    [HttpGet("{id:Guid}")]
    public virtual IActionResult GetByID(Guid id)
    {
        Maybe<TResponse> found = Service.GetByID(id);
        return found.IsSome ? Ok(found.Value) : NotFound(GetNotFoundError(id));
    }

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

    [HttpDelete("{id:Guid}")]
    public virtual IActionResult DeleteByID(Guid id)
    {
        bool deleted = Service.DeleteByID(id);
        return deleted ? NoContent() : NotFound(new NotFoundError(GetNotFoundError(id)));
    }

    protected abstract Guid GetID(TResponse response);

    protected abstract string GetNotFoundError(Guid id);

    protected IActionResult ToResponse<T>(ICollection<T> collection)
        => collection.Count == 0 ? NoContent() : Ok(collection);

    protected IActionResult ToResponse<T>(Guid id, Maybe<T> maybe) => maybe.Match<IActionResult>(
        some => Ok(some),
        () => NotFound(GetNotFoundError(id))
    );
}