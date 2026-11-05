namespace API.Repositories;

public interface IRepository<T> where T : class
{
    public ICollection<T> GetAll();
}