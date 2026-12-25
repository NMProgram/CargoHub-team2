namespace UnitTests.Services;

using API.DTOs;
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
}