namespace UnitTests;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Moq;


public class ShipmentServiceTests
{
    private readonly Mock<IRepository<Shipment>> _mock = new Mock<IRepository<Shipment>>();

    [Fact]
    public void GetAll_Shipments_ReturnsAllShipments()
    {
        // Given
        Shipment[] expected = [ShipmentFactory.ExampleShipment1, ShipmentFactory.ExampleShipment2];

        _mock.Setup(r => r.FindAll()).Returns(expected);
        ShipmentService service = new ShipmentService(_mock.Object);

        // When
        ICollection<ShipmentResponse> results = service.GetAll();

        // Then
        Assert.Equal(expected.Select(ShipmentFactory.ToResponse), results);
    }

    [Fact]
    public void GetAll_NoShipments_ReturnsEmptyArray()
    {
        // Given
        Shipment[] expected = [];
        _mock.Setup(r => r.FindAll()).Returns(expected);
        ShipmentService service = new ShipmentService(_mock.Object);

        // When
        ICollection<ShipmentResponse> response = service.GetAll();

        // Then
        Assert.Empty(response);
    }


    [Fact]
    public void GetByID_Shipment_ReturnsShipmentWithID()
    {
        // Given
        int id = 1;
        Shipment expected = new Shipment { ID = id, CustomerPONumber = "1" };
        _mock.Setup(r => r.FindFirst(shipment => shipment.ID == id)).Returns(expected);
        ShipmentService service = new ShipmentService(_mock.Object);

        // When
        ShipmentResponse? response = service.GetByID(id);

        // Then
        Assert.NotNull(response);
        Assert.Equal(id, response.ID);
    }

    [Fact]
    public void GetByID_NoShipment_ReturnsNull()
    {
        // Given
        int id = 1;
        _mock.Setup(r => r.FindFirst(shipment => shipment.ID == id)).Returns((Shipment?)null);
        ShipmentService service = new ShipmentService(_mock.Object);

        // When
        ShipmentResponse? response = service.GetByID(id);

        // Then
        Assert.Null(response);
    }
}
