namespace UnitTests.Controllers;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using Moq;

public class OrderControllersTests
{
    private readonly Mock<IOrderService> _mock = new Mock<IOrderService>();

    [Fact]
    public void GetAll_Orders_ReturnsOKStatusWithOrders()
    {
        // Given
        ICollection<OrderResponse> orders = [
            OrderFactory.ToResponse(OrderFactory.ExampleOrder1),
            OrderFactory.ToResponse(OrderFactory.ExampleOrder2)
        ];
        _mock.Setup(r => r.GetAll()).Returns(orders);
        OrdersController controller = new OrdersController(_mock.Object);

        // When
        IActionResult results = controller.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(results);
        Assert.Equal(orders, httpResponse.Value);
    }

    [Fact]
    public void GetAll_NoOrders_ReturnsNoContentStatus()
    {
        // Given
        _mock.Setup(r => r.GetAll()).Returns([]);
        OrdersController controller = new OrdersController(_mock.Object);

        // When
        IActionResult results = controller.GetAll();

        // Then
        Assert.IsType<NoContentResult>(results);
    }

    [Fact]
    public void GetByID_Order_ReturnsOkStatusWithOrder()
    {
        // Given
        OrderResponse order = OrderFactory.ToResponse(OrderFactory.ExampleOrder1);
        _mock.Setup(r => r.GetByID(order.ID)).Returns(order);
        OrdersController controller = new OrdersController(_mock.Object);

        // When
        IActionResult response = controller.GetByID(order.ID);

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response);
        OrderResponse result = Assert.IsType<OrderResponse>(httpResponse.Value);
        Assert.Equal(order, result);
    }

    [Fact]
    public void GetByID_NoOrder_ReturnsNoContentStatus()
    {
        // Given
        OrderResponse order = OrderFactory.ToResponse(OrderFactory.ExampleOrder1);
        _mock.Setup(r => r.GetByID(order.ID)).Returns(order);
        OrdersController controller = new OrdersController(_mock.Object);

        // When
        IActionResult response = controller.GetByID(Guid.NewGuid());

        // Then
        Assert.IsType<NotFoundObjectResult>(response);
    }
}