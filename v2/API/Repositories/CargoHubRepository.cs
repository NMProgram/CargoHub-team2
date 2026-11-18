using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace API.Repositories;

using Data;

public class CargoHubRepository<T> : IRepository<T>
where T : class
{
    private readonly CargoHubDbContext _ctx;
    private readonly DbSet<T> _set;

    public CargoHubRepository(CargoHubDbContext context)
    {
        _ctx = context;
        _set = context.Set<T>();
    }

    public void Add(T entity) => _set.Add(entity);

    public void Update(T entity) => _set.Update(entity);

    public void Delete(T entity) => _set.Remove(entity);

    public int SaveChanges() => _ctx.SaveChanges();

    public ICollection<T> FindAll(params Expression<Func<T, object>>[] includes)
    {
        return ApplyIncludes(_set, includes).ToArray();
    }

    public T? FindFirst(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        return ApplyIncludes(_set, includes).FirstOrDefault(predicate);
    }

    public ICollection<T> FindMany(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _set.Where(predicate);
        return ApplyIncludes(query, includes).ToArray();
    }

    private static IQueryable<T> ApplyIncludes(IQueryable<T> query, Expression<Func<T, object>>[] includes)
    {
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return query;
    }
}