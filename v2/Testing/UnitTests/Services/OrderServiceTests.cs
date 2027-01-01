namespace UnitTests.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Bogoware.Monads;

using Moq;


public class OrderServiceTests
{
    private readonly Mock<IRepository<Order>> _mock = new Mock<IRepository<Order>>();

    [Fact]
    public void GetAll_Orders_ReturnsAllOrders()
    {
        // Given
        Guid id1 = Guid.NewGuid();
        Guid id2 = Guid.NewGuid();

        Order[] expected = [new Order { ID = id1, CustomerPONumber = "7372" }, new Order { ID = id2, CustomerPONumber = "7372" }];

        _mock.Setup(r => r.FindAll(o => o.Items)).Returns(expected);
        OrderService service = new OrderService(_mock.Object);

        // When
        ICollection<OrderResponse> results = service.GetAll();

        // Then
        Assert.Contains(results, o => o.ID == id1);
        Assert.Contains(results, o => o.ID == id2);

    }

    [Fact]
    public void GetAll_NoOrders_ReturnsEmptyArray()
    {
        // Given
        Order[] expected = [];
        _mock.Setup(r => r.FindAll(o => o.Items)).Returns(expected);
        OrderService service = new OrderService(_mock.Object);

        // When
        ICollection<OrderResponse> response = service.GetAll();

        // Then
        Assert.Empty(response);
    }


    [Fact]
    public void GetByID_Order_ReturnsOrderWithID()
    {
        // Given
        Guid id = Guid.NewGuid();
        Order expected = new Order { ID = id, CustomerPONumber = "1" };
        _mock.Setup(r => r.FindFirst(order => order.ID == id, o => o.Items)).Returns(expected);
        OrderService service = new OrderService(_mock.Object);

        // When
        Maybe<OrderResponse> response = service.GetByID(id);

        // Then
        Assert.NotNull(response.Value);
        Assert.Equal(id, response.Value.ID);
    }

    [Fact]
    public void GetByID_NoOrder_ReturnsNull()
    {
        // Given
        Guid id = Guid.NewGuid();
        _mock.Setup(r => r.FindFirst(order => order.ID == id, o => o.Items)).Returns((Order?)null);
        OrderService service = new OrderService(_mock.Object);

        // When
        Maybe<OrderResponse> response = service.GetByID(id);

        // Then
        Assert.True(response.IsNone);
    }
}
