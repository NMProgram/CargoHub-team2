namespace API.Controllers;

using API.Errors;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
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
        Result<TResponse> result = Service.Create(request);
        return result.Match<IActionResult>(
            success => CreatedAtAction(nameof(GetByID), new { id = GetID(success) }, success),
            failure: err => err is ConflictError conflict ? Conflict(conflict) : BadRequest(err)
        );
    }

    [HttpPut("{id:Guid}")]
    public virtual IActionResult Update(Guid id, TRequest request)
    {
        Maybe<TResponse> found = Service.GetByID(id);
        Result<TResponse> result = Service.UpdateByID(id, request);
        return result.Match<IActionResult>(
            success => found.IsSome ? Ok(success) : CreatedAtAction(nameof(GetByID), new { id = GetID(success) }, success),
            failure: err => err is ConflictError conflict ? Conflict(conflict) : BadRequest(err)
        );
    }

    [HttpDelete("{id:Guid}")]
    public virtual IActionResult DeleteByID(Guid id)
    {
        bool deleted = Service.DeleteByID(id);
        return deleted ? NoContent() : NotFound(GetNotFoundError(id));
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