namespace UnitTests;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using Moq;

public class LocationControllersTests
{
    private readonly Mock<ILocationService> _mock = new Mock<ILocationService>();

    [Fact]
    public void GetAll_Locations_ReturnsOKStatusWithLocations()
    {
        // Given
        ICollection<LocationResponse> locations = [
            LocationFactory.ToResponse(LocationFactory.ExampleLocation1),
            LocationFactory.ToResponse(LocationFactory.ExampleLocation2)
        ];
        _mock.Setup(r => r.GetAll()).Returns(locations);
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        ActionResult<LocationResponse> results = controller.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(results.Result);
        Assert.Equal(locations, httpResponse.Value);
    }

    [Fact]
    public void GetAll_NoLocations_ReturnsNoContentStatus()
    {
        // Given
        _mock.Setup(r => r.GetAll()).Returns([]);
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        ActionResult<LocationResponse> results = controller.GetAll();

        // Then
        Assert.IsType<NoContentResult>(results.Result);
    }

    [Fact]
    public void GetByID_Location_ReturnsOkStatusWithLocation()
    {
        // Given
        LocationResponse location = LocationFactory.ToResponse(LocationFactory.ExampleLocation1);
        _mock.Setup(r => r.GetByID(location.ID)).Returns(location);
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        ActionResult<LocationResponse> response = controller.GetByID(location.ID);

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response.Result);
        LocationResponse result = Assert.IsType<LocationResponse>(httpResponse.Value);
        Assert.Equal(location, result);
    }

    [Fact]
    public void GetByID_NoLocation_ReturnsNoContentStatus()
    {
        // Given
        LocationResponse location = LocationFactory.ToResponse(LocationFactory.ExampleLocation1);
        _mock.Setup(r => r.GetByID(location.ID)).Returns(location);
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        ActionResult<LocationResponse> response = controller.GetByID(999);

        // Then
        Assert.IsType<NotFoundObjectResult>(response.Result);
    }
}