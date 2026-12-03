using API.DTOs;
using API.Models;
using API.Repositories;
using API.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }


    [HttpGet]
    public ActionResult<OrderResponse> GetAll()
    {
        ICollection<OrderResponse> orders = _service.GetAll();
        return orders.Count == 0 ? NoContent() : Ok(orders);
    }

    [HttpGet("{id:int}")]
    public ActionResult<OrderResponse> GetByID(int id)
    {
        OrderResponse? order = _service.GetByID(id);
        return order is null ? NotFound($"No order with ID {id} was found.") : Ok(order);
    }
}