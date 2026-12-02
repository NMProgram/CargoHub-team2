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

    public ActionResult<Order> GetAll()
    {
        ICollection<Order> orders = _service.GetAll();
        return orders.Count == 0 ? NoContent() : Ok(orders);
    }
    public ActionResult<Order> GetByID(int id)
    {
        Order? order = _service.GetByID(id);
        return order is null ? NotFound() : Ok(order);
    }
}