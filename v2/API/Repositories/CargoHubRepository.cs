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

    public async Task SaveChanges() => await _ctx.SaveChangesAsync();

    public async Task<ICollection<T>> FindAll(params Expression<Func<T, object>>[] includes)
    {
        return await ApplyIncludes(_set, includes).ToArrayAsync();
    }

    public async Task<T?> FindFirst(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        return await ApplyIncludes(_set, includes).FirstOrDefaultAsync(predicate);
    }

    public async Task<ICollection<T>> FindMany(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _set.Where(predicate);
        return await ApplyIncludes(query, includes).ToArrayAsync();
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