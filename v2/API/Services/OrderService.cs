namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class OrderService : IOrderService
{

    private readonly IRepository<Order> _repo;
    public OrderService(IRepository<Order> repo)
    {
        _repo = repo;
    }

    public Result<OrderResponse> Create(OrderRequest request)
    {
        throw new NotImplementedException();
    }

    public bool DeleteByID(Guid id)
    {
        throw new NotImplementedException();
    }

    public ICollection<OrderResponse> GetAll()
    {

        return [.. _repo.FindAll(o => o.Items).Select(OrderFactory.ToResponse)];
    }

    public Maybe<OrderResponse> GetByID(Guid id)
    {
        Order? result = _repo.FindFirst(order => order.ID == id, o => o.Items);
        return result is not null ? OrderFactory.ToResponse(result) : null;
    }

    public Result<OrderResponse> UpdateByID(Guid id, OrderRequest request)
    {
        throw new NotImplementedException();
    }
}
