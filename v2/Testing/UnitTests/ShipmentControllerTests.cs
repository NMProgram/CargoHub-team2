namespace UnitTests;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using Moq;

public class ShipmentControllersTests
{
    private readonly Mock<IShipmentService> _mock = new Mock<IShipmentService>();

    [Fact]
    public void GetAll_Shipments_ReturnsOKStatusWithShipments()
    {
        // Given
        ICollection<ShipmentResponse> shipments = [
            ShipmentFactory.ToResponse(ShipmentFactory.ExampleShipment1),
            ShipmentFactory.ToResponse(ShipmentFactory.ExampleShipment2)
        ];
        _mock.Setup(r => r.GetAll()).Returns(shipments);
        ShipmentsController controller = new ShipmentsController(_mock.Object);

        // When
        IActionResult results = controller.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(results);
        Assert.Equal(shipments, httpResponse.Value);
    }

    [Fact]
    public void GetAll_NoShipments_ReturnsNoContentStatus()
    {
        // Given
        _mock.Setup(r => r.GetAll()).Returns([]);
        ShipmentsController controller = new ShipmentsController(_mock.Object);

        // When
        IActionResult results = controller.GetAll();

        // Then
        Assert.IsType<NoContentResult>(results);
    }

    [Fact]
    public void GetByID_Shipment_ReturnsOkStatusWithShipment()
    {
        // Given
        ShipmentResponse shipment = ShipmentFactory.ToResponse(ShipmentFactory.ExampleShipment1);
        _mock.Setup(r => r.GetByID(shipment.ID)).Returns(shipment);
        ShipmentsController controller = new ShipmentsController(_mock.Object);

        // When
        IActionResult response = controller.GetByID(shipment.ID);

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response);
        ShipmentResponse result = Assert.IsType<ShipmentResponse>(httpResponse.Value);
        Assert.Equal(shipment, result);
    }

    [Fact]
    public void GetByID_NoShipment_ReturnsNoContentStatus()
    {
        // Given
        ShipmentResponse shipment = ShipmentFactory.ToResponse(ShipmentFactory.ExampleShipment1);
        _mock.Setup(r => r.GetByID(shipment.ID)).Returns(shipment);
        ShipmentsController controller = new ShipmentsController(_mock.Object);

        // When
        IActionResult response = controller.GetByID(999);

        // Then
        Assert.NotNull(response);
        Assert.IsType<NotFoundObjectResult>(response);
    }
}