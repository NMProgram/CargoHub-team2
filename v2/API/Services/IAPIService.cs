namespace API.Services;

using Bogoware.Monads;

public interface IAPIService<TRequest, TResponse>
{
    ICollection<TResponse> GetAll();
    Maybe<TResponse> GetByID(int id);
    Result<TResponse> Create(TRequest request);
    Result<TResponse> UpdateByID(int id, TRequest request);
    bool DeleteByID(int id);
}
