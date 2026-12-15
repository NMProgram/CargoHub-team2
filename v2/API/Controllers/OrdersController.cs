namespace API.Controllers;

using API.DTOs;
using API.Monads;
using API.Services;

using Microsoft.AspNetCore.Mvc;

public class OrdersController : APIController
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    public override IActionResult GetAll()
    {
        ICollection<OrderResponse> orders = _service.GetAll();
        return ToResponse(orders);
    }

    public override IActionResult GetByID(int id)
    {
        Maybe<OrderResponse> order = _service.GetByID(id);
        return ToResponse(order, $"No order with ID {id} was found.");
    }

    [HttpGet("/{id:int}/items")]
    public IActionResult GetOrderItems(int id)
    {
        Maybe<OrderResponse> order = _service.GetByID(id);
        if(!order.HasValue) return ToResponse(order, $"No order with id {id} could be found.");

        return ToResponse(order.Value.Items);
    }
}