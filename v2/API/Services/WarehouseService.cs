using API.Models;
using API.Repositories;

namespace API.Services;

public class WarehouseService(IRepository<Warehouse> repo)
{
    public ICollection<Warehouse> GetWarehouses() => repo.GetAll();
}