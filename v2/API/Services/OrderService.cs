namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

public class OrderService : IOrderService
{

    private readonly IRepository<Order> _repo;
    public OrderService(IRepository<Order> repo)
    {
        _repo = repo;
    }

    public ICollection<OrderResponse> GetAll()
    {

        return [.. _repo.FindAll().Select(OrderFactory.ToResponse)];
    }

    public OrderResponse? GetByID(int id)
    {
        Order? result = _repo.FindFirst(order => order.ID == id);
        return result is not null ? OrderFactory.ToResponse(result) : null;
    }

}
