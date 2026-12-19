namespace UnitTests.Controllers;

using API.Controllers;
using API.DTOs;
using API.Errors;
using API.Factories;
using API.Services;

using Bogoware.Monads;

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
        IActionResult response = controller.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response);
        Assert.Equal(warehouses, httpResponse.Value);
    }

    [Fact]
    public void GetAll_NoWarehouses_ReturnsNoContentStatus()
    {
        // Given
        _mock.Setup(r => r.GetAll()).Returns([]);
        WarehousesController controller = new WarehousesController(_mock.Object);

        // When
        IActionResult response = controller.GetAll();

        // Then
        Assert.IsType<NoContentResult>(response);
    }

    [Fact]
    public void GetByID_Warehouse_ReturnsOkStatusWithWarehouse()
    {
        // Given
        WarehouseResponse warehouse = WarehouseFactory.ToResponse(WarehouseFactory.ExampleWarehouse1);
        _mock.Setup(r => r.GetByID(warehouse.ID)).Returns(warehouse);
        WarehousesController controller = new WarehousesController(_mock.Object);

        // When
        IActionResult response = controller.GetByID(warehouse.ID);

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response);
        WarehouseResponse result = Assert.IsType<WarehouseResponse>(httpResponse.Value);
        Assert.Equal(warehouse, result);
    }

    [Fact]
    public void GetByID_NoWarehouse_ReturnsNoFound()
    {
        // Given
        WarehouseResponse warehouse = WarehouseFactory.ToResponse(WarehouseFactory.ExampleWarehouse1);
        _mock.Setup(r => r.GetByID(warehouse.ID)).Returns(warehouse);
        WarehousesController controller = new WarehousesController(_mock.Object);

        // When
        IActionResult response = controller.GetByID(Guid.NewGuid());

        // Then
        Assert.IsType<NotFoundObjectResult>(response);
    }

    [Fact]
    public void GetAllLocations_WarehouseWithLocationsFound_ReturnsOKResponse()
    {
        // Setup
        LocationResponse[] locations = [
            LocationFactory.ToResponse(LocationFactory.ExampleLocation1),
            LocationFactory.ToResponse(LocationFactory.ExampleLocation2)
        ];
        WarehouseResponse warehouse = WarehouseFactory.WithLocations(locations);
        _mock.Setup(w => w.GetByID(warehouse.ID)).Returns(warehouse);

        // Given
        WarehousesController ctr = new WarehousesController(_mock.Object);

        // When
        IActionResult result = ctr.GetLocations(warehouse.ID);

        // Then
        OkObjectResult response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(locations, response.Value);
    }

    [Fact]
    public void GetAllLocations_WarehouseNotFound_ReturnsNotFoundWithError()
    {
        // Setup
        Guid id = Guid.NewGuid();
        _mock.Setup(w => w.GetByID(id)).Returns((WarehouseResponse?)null);

        // Given
        WarehousesController ctr = new WarehousesController(_mock.Object);

        // When
        IActionResult result = ctr.GetLocations(id);

        // Then
        NotFoundObjectResult response = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(response.Value);
    }

    [Fact]
    public void GetAllLocations_NoLocationsFound_ReturnsNoContent()
    {
        // Setup
        WarehouseResponse warehouse = WarehouseFactory.ToResponse(WarehouseFactory.ExampleWarehouse1);
        _mock.Setup(w => w.GetByID(warehouse.ID)).Returns(warehouse);

        // Given
        WarehousesController ctr = new WarehousesController(_mock.Object);

        // When
        IActionResult result = ctr.GetLocations(warehouse.ID);

        // Then
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void Create_Success_ReturnsCreatedWithResponse()
    {
        // Setup
        WarehouseResponse warehouse = WarehouseFactory.ToResponse(WarehouseFactory.ExampleWarehouse1);
        _mock.Setup(s => s.Create(It.IsAny<WarehouseRequest>()))
            .Returns(Result.Success(warehouse));

        // Given
        WarehousesController ctr = new WarehousesController(_mock.Object);

        // When
        IActionResult result = ctr.Create(It.IsAny<WarehouseRequest>());

        // Then
        CreatedAtActionResult response = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(warehouse, response.Value);
    }

    [Fact]
    public void Create_LogicalError_ReturnsBadRequest()
    {
        // Setup
        _mock.Setup(s => s.Create(It.IsAny<WarehouseRequest>()))
            .Returns(Result.Failure<WarehouseResponse>("Error"));

        // Given
        WarehousesController ctr = new WarehousesController(_mock.Object);

        // When
        IActionResult result = ctr.Create(It.IsAny<WarehouseRequest>());

        // Then
        BadRequestObjectResult response = Assert.IsType<BadRequestObjectResult>(result);
        Assert.IsType<LogicError>(response.Value);
    }

    [Fact]
    public void Create_ConflictError_ReturnsConflict()
    {
        // Setup
        _mock.Setup(s => s.Create(It.IsAny<WarehouseRequest>()))
            .Returns(Result.Failure<WarehouseResponse>(new ConflictError("Error")));

        // Given
        WarehousesController ctr = new WarehousesController(_mock.Object);

        // When
        IActionResult result = ctr.Create(It.IsAny<WarehouseRequest>());

        // Then
        ConflictObjectResult response = Assert.IsType<ConflictObjectResult>(result);
        Assert.IsType<ConflictError>(response.Value);
    }
}