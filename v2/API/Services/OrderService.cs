using API.Models;
using API.Repositories;

namespace API.Services;


public class OrderService : IOrderService
{
    
    private readonly IRepository<Order> _repo;
    public OrderService(IRepository<Order> repo)
    {
        _repo = repo;
    }

    public ICollection<Order> GetAll()
    {
        
        return _repo.FindAll();
    }

    public Order? GetByID(int id)
    {
        return _repo.FindFirst(order => order.ID == id);
    }

}
