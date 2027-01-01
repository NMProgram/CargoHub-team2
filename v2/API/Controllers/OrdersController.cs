namespace API.Controllers;

using API.DTOs;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Mvc;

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

    [HttpGet("{id:Guid}/items")]
    public IActionResult GetItems(Guid id)
    {
        Maybe<OrderResponse> order = Service.GetByID(id);
        return order.Match<IActionResult>(some => ToResponse(some.Items), () => NotFound(GetNotFoundError(id)));
    }

    [HttpGet("{id:Guid}/orderitems")]
    public IActionResult GetOrderItems(Guid id)
    {
        Maybe<OrderResponse> order = Service.GetByID(id);
        return order.Match<IActionResult>(some => ToResponse(some.OrderItems), () => NotFound(GetNotFoundError(id)));
    }
}