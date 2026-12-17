namespace API.Controllers;

using API.DTOs;
using API.Services;

public class OrdersController : APIController<OrderRequest, OrderResponse>
{
    public OrdersController(IOrderService service) : base(service)
    {
    }

    protected override int GetID(OrderResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(int id)
    {
        return $"No order with ID {id} was found.";
    }
}