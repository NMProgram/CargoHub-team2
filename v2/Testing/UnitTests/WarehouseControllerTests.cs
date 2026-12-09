namespace UnitTests;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using Moq;

public class WarehouseControllersTests
{
    private readonly Mock<IWarehouseService> _mock = new Mock<IWarehouseService>();

    [Fact]
    public void GetAll_Warehouses_ReturnsOKStatusWithWarehouses()
    {
        // Given
        ICollection<WarehouseResponse> warehouses = [
            WarehouseFactory.ToResponse(WarehouseFactory.ExampleWarehouse1),
            WarehouseFactory.ToResponse(WarehouseFactory.ExampleWarehouse2)
        ];
        _mock.Setup(r => r.GetAll()).Returns(warehouses);
        WarehousesController controller = new WarehousesController(_mock.Object);

        // When
        ActionResult<WarehouseResponse> results = controller.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(results.Result);
        Assert.Equal(warehouses, httpResponse.Value);
    }

    [Fact]
    public void GetAll_NoWarehouses_ReturnsNoContentStatus()
    {
        // Given
        _mock.Setup(r => r.GetAll()).Returns([]);
        WarehousesController controller = new WarehousesController(_mock.Object);

        // When
        ActionResult<WarehouseResponse> results = controller.GetAll();

        // Then
        Assert.IsType<NoContentResult>(results.Result);
    }

    [Fact]
    public void GetByID_Warehouse_ReturnsOkStatusWithWarehouse()
    {
        // Given
        WarehouseResponse warehouse = WarehouseFactory.ToResponse(WarehouseFactory.ExampleWarehouse1);
        _mock.Setup(r => r.GetByID(warehouse.ID)).Returns(warehouse);
        WarehousesController controller = new WarehousesController(_mock.Object);

        // When
        ActionResult<WarehouseResponse> response = controller.GetByID(warehouse.ID);

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response.Result);
        WarehouseResponse result = Assert.IsType<WarehouseResponse>(httpResponse.Value);
        Assert.Equal(warehouse, result);
    }

    [Fact]
    public void GetByID_NoWarehouse_ReturnsNoContentStatus()
    {
        // Given
        WarehouseResponse warehouse = WarehouseFactory.ToResponse(WarehouseFactory.ExampleWarehouse1);
        _mock.Setup(r => r.GetByID(warehouse.ID)).Returns(warehouse);
        WarehousesController controller = new WarehousesController(_mock.Object);

        // When
        ActionResult<WarehouseResponse> response = controller.GetByID(999);

        // Then
        Assert.IsType<NotFoundObjectResult>(response.Result);
    }
}