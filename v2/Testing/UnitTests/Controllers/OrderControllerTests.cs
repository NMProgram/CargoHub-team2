namespace UnitTests.Controllers;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Models;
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
    public void GetByID_NoOrder_ReturnsNotFound()
    {
        // Given
        OrderResponse order = OrderFactory.ToResponse(OrderFactory.ExampleOrder1);
        _mock.Setup(r => r.GetByID(order.ID)).Returns(order);
        OrdersController controller = new OrdersController(_mock.Object);

        // When
        IActionResult response = controller.GetByID(999);

        // Then
        Assert.IsType<NotFoundObjectResult>(response);
    }

    [Fact]
    public void GetItems_ReturnsOK()
    {
        // Given
        ICollection<ItemResponse> items = [ItemFactory.ToResponse(ItemFactory.KhaKaiSoep), ItemFactory.ToResponse(ItemFactory.SummerSprinkles)];
        OrderResponse order = OrderFactory.WithItems(items);
        _mock.Setup(o => o.GetByID(order.ID)).Returns(order);
        OrdersController ctr = new OrdersController(_mock.Object);

        // When
        IActionResult result = ctr.GetItems(order.ID);

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(httpResponse.Value, items);

    }

    [Fact]
    public void GetItems_DoesntExist_ReturnsNotFound()
    {
        // given
        int id = -1;
        _mock.Setup(o => o.GetByID(id)).Returns((OrderResponse?)null);
        OrdersController ctr = new OrdersController(_mock.Object);

        // when
        IActionResult result = ctr.GetItems(id);

        // then
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public void GetItems_ReturnsEmpty()
    {
        // given
        OrderResponse order = OrderFactory.WithItems([]);
        _mock.Setup(o => o.GetByID(order.ID)).Returns(order);
        OrdersController ctr = new OrdersController(_mock.Object);

        // when
        IActionResult result = ctr.GetItems(order.ID);

        // then
        Assert.NotNull(result);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void GetOrderItems_ReturnsOK()
    {
        // given
        ICollection<OrderItemResponse> orderitems = [OrderItemFactory.ToResponse(OrderItemFactory.ExampleOrderItem1), OrderItemFactory.ToResponse(OrderItemFactory.ExampleOrderItem2)];
        OrderResponse order = OrderFactory.WithOrderItems(orderitems);
        _mock.Setup(o => o.GetByID(order.ID)).Returns(order);
        OrdersController ctr = new OrdersController(_mock.Object);

        // when
        IActionResult result = ctr.GetOrderItems(order.ID);

        // then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(httpResponse.Value, orderitems);
    }

    [Fact]
    public void GetOrderItems_DoesntExist_ReturnsNotFound()
    {
        // given
        int id = -1;
        _mock.Setup(o => o.GetByID(id)).Returns((OrderResponse?)null);
        OrdersController ctr = new OrdersController(_mock.Object);

        // when
        IActionResult result = ctr.GetOrderItems(id);

        // then
        Assert.IsType<NotFoundObjectResult>(result);

    }

    [Fact]
    public void GetOrderItems_ReturnsEmpty()
    {
        // given
        OrderResponse order = OrderFactory.WithOrderItems([]);
        _mock.Setup(o => o.GetByID(order.ID)).Returns(order);
        OrdersController ctr = new OrdersController(_mock.Object);

        // when
        IActionResult result = ctr.GetOrderItems(order.ID);

        // then
        Assert.IsType<NoContentResult>(result);
    }
}