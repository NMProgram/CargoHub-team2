using System.Linq.Expressions;

namespace API.Repositories;

public interface IRepository<T>
where T : class
{
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
    int SaveChanges();
    ICollection<T> FindAll(params Expression<Func<T, object>>[] includes);
    T? FindFirst(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
    ICollection<T> FindMany(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
}
