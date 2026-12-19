namespace API.Services;

using Bogoware.Monads;

public interface IAPIService<TRequest, TResponse>
{
    ICollection<TResponse> GetAll();
    Maybe<TResponse> GetByID(Guid id);
    Result<TResponse> Create(TRequest request);
    Result<TResponse> UpdateByID(Guid id, TRequest request);
    bool DeleteByID(Guid id);
}
