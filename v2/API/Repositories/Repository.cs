using API.Models;
using Microsoft.EntityFrameworkCore;
using Project.Data;

namespace API.Repositories;

public class Repository<T>(CargoDbContext context) : IRepository<T>
where T : class
{
    public ICollection<T> GetAll() => context.Set<T>().ToArray();
}