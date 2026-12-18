namespace API.Controllers;

using System.Xml.Serialization;

using API.DTOs;
using API.Services;

using Bogoware.Monads;

using Microsoft.AspNetCore.Mvc;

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

    [HttpGet("{id:int}/items")]
    public IActionResult GetItems(int id)
    {
        Maybe<OrderResponse> order = Service.GetByID(id);
        return order.Match<IActionResult>(some => ToResponse(some.Items), () => NotFound(GetNotFoundError(id)));
    }

    [HttpGet("{id:int}/orderitems")]
    public IActionResult GetOrderItems(int id)
    {
        Maybe<OrderResponse> order = Service.GetByID(id);
        return order.Match<IActionResult>(some => ToResponse(some.OrderItems), () => NotFound(GetNotFoundError(id)));
    }
}