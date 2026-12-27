namespace UnitTests.Services;

using API.DTOs;
using API.Errors;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Bogoware.Monads;

using Moq;


public class LocationServiceTests
{
    private readonly Mock<IRepository<Location>> _locations = new Mock<IRepository<Location>>();

    private readonly Mock<IRepository<Warehouse>> _warehouses = new Mock<IRepository<Warehouse>>();

    private static LocationRequest BaseRequest(Guid warehouseID) => new LocationRequest
    {
        WarehouseID = warehouseID,
        Code = "XXX-XXX-X00-X00-X00",
        Name = "Zone X Aisle 00 Rack 00 Bin 00"
    };

    [Fact]
    public void GetAll_Locations_ReturnsAllLocations()
    {
        // Given
        Location[] expected = [LocationFactory.ExampleLocation1, LocationFactory.ExampleLocation2];

        _locations.Setup(r => r.FindAll()).Returns(expected);
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        ICollection<LocationResponse> results = service.GetAll();

        // Then
        Assert.Equal(expected.Select(LocationFactory.ToResponse), results);
    }

    [Fact]
    public void GetAll_NoLocations_ReturnsEmptyArray()
    {
        // Given
        Location[] expected = [];
        _locations.Setup(r => r.FindAll()).Returns(expected);
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        ICollection<LocationResponse> response = service.GetAll();

        // Then
        Assert.Empty(response);
    }


    [Fact]
    public void GetByID_Location_ReturnsLocationWithID()
    {
        // Given
        Guid id = Guid.NewGuid();
        Location expected = new Location { ID = id, Code = "ABC-123", Name = "Zone A, Aisle 9" };
        _locations.Setup(r => r.FindFirst(location => location.ID == id)).Returns(expected);
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        Maybe<LocationResponse> response = service.GetByID(id);

        // Then
        Assert.NotNull(response.Value);
        Assert.Equal(id, response.Value.ID);
    }

    [Fact]
    public void GetByID_NoLocation_ReturnsNull()
    {
        // Given
        Guid id = Guid.NewGuid();
        _locations.Setup(r => r.FindFirst(location => location.ID == id)).Returns((Location?)null);
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        Maybe<LocationResponse> response = service.GetByID(id);

        // Then
        Assert.Null(response.Value);
    }

    [Fact]
    public void Create_ValidLocation_AddsAndReturnsSuccessWithLocation()
    {
        // Setup
        Warehouse warehouse = WarehouseFactory.ExampleWarehouse1;
        LocationRequest req = BaseRequest(warehouse.ID);

        _warehouses.Setup(r => r.FindFirst(w => w.ID == req.WarehouseID))
            .Returns(warehouse)
            .Verifiable();

        // Given
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        Result<LocationResponse> response = service.Create(req);

        // Then
        Assert.True(response.IsSuccess);
        Assert.NotNull(response.Value);
        _locations.Verify(l => l.Add(It.IsAny<Location>()), Times.Once());
        _locations.Verify(l => l.SaveChanges(), Times.Once());
        _warehouses.Verify();
    }

    [Fact]
    public void Create_WarehouseNotFound_ReturnsFailure()
    {
        // Setup
        LocationRequest req = BaseRequest(warehouseID: Guid.NewGuid());

        _warehouses.Setup(r => r.FindFirst(w => w.ID == req.WarehouseID))
            .Returns(default(Warehouse));

        // Given
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        Result<LocationResponse> response = service.Create(req);

        // Then
        Assert.False(response.IsSuccess);
        Assert.IsType<NotFoundError>(response.Error);
        _locations.Verify(l => l.SaveChanges(), Times.Never());
    }

    [Fact]
    public void Create_DuplicateCode_ReturnsFailure()
    {
        // Setup
        Warehouse warehouse = WarehouseFactory.ExampleWarehouse1;
        LocationRequest req = BaseRequest(warehouse.ID);

        _locations.Setup(r => r.FindFirst(l => l.Code == req.Code))
            .Returns(LocationFactory.ExampleLocation1);

        // Given
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        Result<LocationResponse> response = service.Create(req);

        // Then
        Assert.False(response.IsSuccess);
        Assert.IsType<ConflictError>(response.Error);
        _locations.Verify(l => l.SaveChanges(), Times.Never());
    }

    [Fact]
    public void UpdateByID_ValidLocation_ReturnsSuccessWithUpdatedLocation()
    {
        // Setup
        DateTimeOffset timeExecuted = DateTimeOffset.UtcNow;

        Guid id = Guid.NewGuid();
        LocationRequest req = BaseRequest(It.IsAny<Guid>());
        Location exp = LocationFactory.ExampleLocation1;

        _locations.Setup(r => r.FindFirst(l => l.ID == id))
            .Returns(exp);

        _warehouses.Setup(r => r.FindFirst(w => w.ID == req.WarehouseID))
            .Returns(WarehouseFactory.ExampleWarehouse1);

        // Given
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        Result<LocationResponse> response = service.UpdateByID(id, req);

        // Then
        Assert.True(response.IsSuccess);
        Assert.NotNull(response.Value);
        Assert.Equal(req.Name, response.Value.Name);
        Assert.Equal(req.Code, response.Value.Code);
        Assert.True(exp.UpdatedAt > timeExecuted);
        _locations.Verify(l => l.SaveChanges(), Times.Once());
    }

    [Fact]
    public void UpdateByID_LocationNotFound_ReturnsNotFoundError()
    {
        // Setup
        Guid id = Guid.NewGuid();
        LocationRequest req = BaseRequest(It.IsAny<Guid>());

        _locations.Setup(r => r.FindFirst(l => l.ID == id))
            .Returns(default(Location))
            .Verifiable();

        // Given
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        Result<LocationResponse> response = service.UpdateByID(id, req);

        // Then
        Assert.True(response.IsFailure);
        Assert.IsType<NotFoundError>(response.Error);
        _locations.Verify();
        _locations.Verify(l => l.SaveChanges(), Times.Never());
    }

    [Fact]
    public void UpdateByID_WarehouseNotFound_ReturnsNotFoundError()
    {
        // Setup
        Guid id = Guid.NewGuid();
        Warehouse warehouse = WarehouseFactory.ExampleWarehouse1;
        LocationRequest req = BaseRequest(warehouse.ID);

        _locations.Setup(r => r.FindFirst(l => l.ID == id))
            .Returns(LocationFactory.ExampleLocation1);

        _warehouses.Setup(r => r.FindFirst(w => w.ID == req.WarehouseID))
            .Returns(default(Warehouse))
            .Verifiable();

        // Given
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        Result<LocationResponse> response = service.UpdateByID(id, req);

        // Then
        Assert.True(response.IsFailure);
        Assert.IsType<NotFoundError>(response.Error);
        _warehouses.Verify();
        _locations.Verify(l => l.SaveChanges(), Times.Never());
    }

    [Fact]
    public void UpdateByID_DuplicateCode_ReturnsConflictError()
    {
        // Setup
        Guid id = Guid.NewGuid();
        Warehouse warehouse = WarehouseFactory.ExampleWarehouse1;
        LocationRequest req = BaseRequest(warehouse.ID);

        _locations.Setup(r => r.FindFirst(l => l.ID == id))
            .Returns(LocationFactory.ExampleLocation1);

        _locations.Setup(r => r.FindFirst(l => l.Code == req.Code))
            .Returns(LocationFactory.ExampleLocation1)
            .Verifiable();

        // Given
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        Result<LocationResponse> response = service.UpdateByID(id, req);

        // Then
        Assert.True(response.IsFailure);
        Assert.IsType<ConflictError>(response.Error);
        _locations.Verify();
        _locations.Verify(l => l.SaveChanges(), Times.Never());
    }

    [Fact]
    public void DeleteByID_Found_SavesAndReturnsTrue()
    {
        // Setup
        Location exp = LocationFactory.ExampleLocation1;
        Guid id = exp.ID;
        _locations.Setup(r => r.FindFirst(l => l.ID == id))
            .Returns(exp)
            .Verifiable();

        // Given
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        bool deleted = service.DeleteByID(id);

        // Then
        Assert.True(deleted);
        _locations.Verify();
        _locations.Verify(l => l.Delete(exp), Times.Once());
        _locations.Verify(l => l.SaveChanges(), Times.Once());
    }

    [Fact]
    public void DeleteByID_NotFound_DoesNotSaveAndReturnsFalse()
    {
        // Setup
        Guid id = Guid.NewGuid();
        _locations.Setup(r => r.FindFirst(l => l.ID == id))
            .Returns(default(Location))
            .Verifiable();

        // Given
        LocationService service = new LocationService(_locations.Object, _warehouses.Object);

        // When
        bool deleted = service.DeleteByID(id);

        // Then
        Assert.False(deleted);
        _locations.Verify();
        _locations.Verify(l => l.Delete(It.IsAny<Location>()), Times.Never());
        _locations.Verify(l => l.SaveChanges(), Times.Never());
    }
}