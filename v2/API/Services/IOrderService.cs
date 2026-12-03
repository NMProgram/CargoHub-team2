namespace API.Services;

using API.DTOs;
using API.Models;

public interface IOrderService
{
    ICollection<OrderResponse> GetAll();
    OrderResponse? GetByID(int id);
}
