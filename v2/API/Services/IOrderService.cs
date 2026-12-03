namespace API.Services;

using API.DTOs;

public interface IOrderService
{
    ICollection<OrderResponse> GetAll();
    OrderResponse? GetByID(int id);
}
