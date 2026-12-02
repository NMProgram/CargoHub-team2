using API.Models;
using API.Repositories;
using API.Services;
using Moq;


namespace UnitTests;

public class OrderServiceTests
{
    private readonly Mock<IRepository<Order>> _mock = new Mock<IRepository<Order>>();

    [Fact]
    public void GetAll_Orders_ReturnsAllOrders()
    {
        // Given
        Order[] expected = [new Order{ ID = 1, CustomerPONumber = "1" }, new Order { ID = 2, CustomerPONumber = "2"}];
        _mock.Setup(r => r.FindAll()).Returns(expected);
        OrderService service = new OrderService(_mock.Object);

        // When
        ICollection<Order> results = service.GetAll();

        // Then
        Assert.Equal(expected, results);
    }

    [Fact]
    public void GetAll_NoOrders_ReturnsEmptyArray()
    {
        // Given
        Order[] expected = [];
        _mock.Setup(r => r.FindAll()).Returns(expected);
        OrderService service = new OrderService(_mock.Object);

        // When
        ICollection<Order> results = service.GetAll();

        // Then
        Assert.Empty(results);
    }


    [Fact]
    public void GetByID_Order_ReturnsOrderWithID()
    {
        // Given
        Order expected = new Order{ ID = 1, CustomerPONumber = "1" };
        _mock.Setup(r => r.FindFirst(order => order.ID == 1)).Returns(expected);
        OrderService service = new OrderService(_mock.Object);

        // When
        Order? results = service.GetByID(expected.ID);

        // Then
        Assert.Equal(expected, results);
    }

    [Fact]
    public void GetByID_NoOrder_ReturnsNull()
    {
        // Given
        Order expected = new Order{ ID = 1, CustomerPONumber = "1" };
        _mock.Setup(r => r.FindFirst(order => order.ID == 2)).Returns(expected);
        OrderService service = new OrderService(_mock.Object);

        // When
        Order? results = service.GetByID(expected.ID);

        // Then
        Assert.Null(results);
    }
}
