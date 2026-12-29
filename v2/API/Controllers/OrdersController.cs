namespace API.Controllers;

using API.DTOs;
using API.Services;

public class OrdersController : APIController<OrderRequest, OrderResponse>
{
    public OrdersController(IOrderService service) : base(service)
    {
    }

    protected override Guid GetID(OrderResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(Guid id)
    {
        return $"No order with ID {id} was found.";
    }
}