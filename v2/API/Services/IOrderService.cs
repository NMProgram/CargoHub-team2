using API.Models;

namespace API.Services;

public interface IOrderService
{
    ICollection<Order> GetAll();
    Order? GetByID(int id);
}
