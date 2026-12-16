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

// public abstract class APIService<TEntity, TRequest, TResponse>
// where TEntity : class, IEntity
// {
//     protected readonly IRepository<TEntity> EntityRepo;

//     protected APIService(IRepository<TEntity> repo)
//     {
//         EntityRepo = repo;
//     }

//     public virtual ICollection<TResponse> GetAll()
//     {
//         return [..EntityRepo.FindAll().Select(ToResponse)];
//     }

//     public virtual Maybe<TResponse> GetByID(int id)
//     {
//         Maybe<TEntity> found = EntityRepo.FindFirst(e => e.ID == id, Includes);
//         return found.IsSome ? ToResponse(found.Value!) : default;
//     }

//     public virtual Result<TResponse> Create(TRequest request)
//     {
//         Maybe<string> err = Validate(request);
//         return err.Match(
//             Result.Failure<TResponse>,
//             () =>
//             {
//                 TEntity entity = FromRequest(request);
//                 EntityRepo.Add(entity);
//                 EntityRepo.SaveChanges();
//                 return Result.Success(ToResponse(entity));
//             }
//         );
//     }

//     public virtual Result<TResponse> UpdateByID(int id, TRequest request)
//     {
//         Maybe<string> err = Validate(request);
//         return err.Match(
//             Result.Failure<TResponse>,
//             () =>
//             {
//                 Maybe<TEntity> found = EntityRepo.FindFirst(e => e.ID == id, Includes);
//                 if (found.IsSome)
//                 {
//                     SetUpdates(found.Value!, request);
//                     EntityRepo.SaveChanges();
//                 }

//                 return Result.Success(ToResponse(FromRequest(request)));
//             }
//         );
//     }

//     public virtual bool DeleteByID(int id)
//     {
//         Maybe<TEntity> found = EntityRepo.FindFirst(e => e.ID == id, Includes);
//         return found.Match(
//             some =>
//             {
//                 EntityRepo.Delete(some);
//                 EntityRepo.SaveChanges();
//                 return true;
//             },
//             () => false
//         );
//     }

//     protected abstract Expression<Func<TEntity, object>>[] Includes { get; }

//     protected abstract TEntity FromRequest(TRequest request);
//     protected abstract TResponse ToResponse(TEntity entity);

//     protected abstract Maybe<string> Validate(TRequest request);

//     protected abstract void SetUpdates(TEntity old, TRequest @new);

// }
