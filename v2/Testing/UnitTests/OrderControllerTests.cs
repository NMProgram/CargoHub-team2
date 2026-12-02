using API.Models;
using API.Controllers;
using API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTests;

public class OrderControllersTests
{
    private readonly Mock<IOrderService> _mock = new Mock<IOrderService>();

    [Fact]
    public void GetAll_Orders_ReturnsOKStatusWithOrders()
    {
        // Given
        ICollection<Order> orders = [ new Order{ ID = 1, CustomerPONumber = "1"}, new Order{ ID = 2, CustomerPONumber = "2" }];
        _mock.Setup(r => r.GetAll()).Returns(orders);
        OrdersController service = new OrdersController(_mock.Object);

        // When
        ActionResult<Order> results = service.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(results.Result);
        Assert.Equal(orders, httpResponse.Value);    
    }

    [Fact]
    public void GetAll_NoOrders_ReturnsNoContentStatus()
    {
        // Given
        ICollection<Order> orders = [];
        _mock.Setup(r => r.GetAll()).Returns(orders);
        OrdersController service = new OrdersController(_mock.Object);

        // When
        ActionResult<Order> results = service.GetAll();

        // Then
        Assert.IsType<NoContentResult>(results.Result); 
    }

    [Fact]
    public void GetByID_Order_ReturnsOkStatusWithOrder()
    {
        int id = 1;
        // Given
        Order order = new Order{ ID = id, CustomerPONumber = "1"};
        _mock.Setup(r => r.GetByID(id)).Returns(order);
        OrdersController service = new OrdersController(_mock.Object);

        // When
        ActionResult<Order> result = service.GetByID(id);

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(order, httpResponse.Value);    
    }

    [Fact]
    public void GetByID_NoOrder_ReturnsNoContentStatus()
    {
        int id = 1;
        // Given
        Order order = new Order{ ID = id, CustomerPONumber = "1"};
        _mock.Setup(r => r.GetByID(id)).Returns(order);
        OrdersController service = new OrdersController(_mock.Object);

        // When
        ActionResult<Order> result = service.GetByID(999);

        // Then
        Assert.IsType<NotFoundResult>(result.Result); 
    }
}