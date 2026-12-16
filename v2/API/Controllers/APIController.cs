namespace API.Controllers;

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

    [HttpGet("{id:int}")]
    public virtual IActionResult GetByID(int id)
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
            failure: BadRequest
        );
    }

    [HttpPut("{id:int}")]
    public virtual IActionResult Update(int id, TRequest request)
    {
        Maybe<TResponse> found = Service.GetByID(id);
        Result<TResponse> result = Service.UpdateByID(id, request);
        return result.Match<IActionResult>(
            success => found.IsSome ? Ok(found.Value) : CreatedAtAction(nameof(GetByID), new { id = GetID(success) }, success),
            failure: BadRequest
        );
    }

    [HttpDelete("{id:int}")]
    public virtual IActionResult DeleteByID(int id)
    {
        bool deleted = Service.DeleteByID(id);
        return deleted ? NoContent() : NotFound(GetNotFoundError(id));
    }

    protected abstract int GetID(TResponse response);

    protected abstract string GetNotFoundError(int id);

    protected IActionResult ToResponse<T>(ICollection<T> collection)
        => collection.Count == 0 ? NoContent() : Ok(collection);

    protected IActionResult ToResponse<T>(int id, Maybe<T> maybe) => maybe.Match<IActionResult>(
        some => Ok(some),
        () => NotFound(GetNotFoundError(id))
    );
}