namespace UnitTests.Controllers;

using API.Controllers;
using API.DTOs;
using API.Errors;
using API.Factories;
using API.Models;
using API.Services;

using Bogoware.Monads;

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
        IActionResult results = controller.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(results);
        Assert.Equal(locations, httpResponse.Value);
    }

    [Fact]
    public void GetAll_NoLocations_ReturnsNoContentStatus()
    {
        // Given
        _mock.Setup(r => r.GetAll()).Returns([]);
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        IActionResult results = controller.GetAll();

        // Then
        Assert.IsType<NoContentResult>(results);
    }

    [Fact]
    public void GetByID_Location_ReturnsOkStatusWithLocation()
    {
        // Given
        LocationResponse location = LocationFactory.ToResponse(LocationFactory.ExampleLocation1);
        _mock.Setup(r => r.GetByID(location.ID)).Returns(location);
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        IActionResult response = controller.GetByID(location.ID);

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response);
        LocationResponse result = Assert.IsType<LocationResponse>(httpResponse.Value);
        Assert.Equal(location, result);
    }

    [Fact]
    public void GetByID_NoLocation_ReturnsNotFound()
    {
        // Given
        LocationResponse location = LocationFactory.ToResponse(LocationFactory.ExampleLocation1);
        _mock.Setup(r => r.GetByID(location.ID)).Returns(location);
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        IActionResult response = controller.GetByID(Guid.NewGuid());

        // Then
        Assert.IsType<NotFoundObjectResult>(response);
    }

    [Fact]
    public void Create_ValidLocation_ReturnsCreated()
    {
        // Setup
        Location exp = LocationFactory.ExampleLocation1;

        _mock.Setup(s => s.Create(It.IsAny<LocationRequest>()))
            .Returns(Result.Success(LocationFactory.ToResponse(exp)))
            .Verifiable();

        // Given
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        IActionResult response = controller.Create(It.IsAny<LocationRequest>());

        // Then
        Assert.IsType<CreatedAtActionResult>(response);
        _mock.Verify();
    }

    [Fact]
    public void Create_ConflictError_ReturnsConflict()
    {
        // Setup
        Error err = new ConflictError("Error");

        _mock.Setup(s => s.Create(It.IsAny<LocationRequest>()))
            .Returns(Result.Failure<LocationResponse>(err))
            .Verifiable();

        // Given
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        IActionResult response = controller.Create(It.IsAny<LocationRequest>());

        // Then
        var result = Assert.IsType<ConflictObjectResult>(response);
        Assert.Equal(err, result.Value);
        _mock.Verify();
    }

    [Fact]
    public void Create_NotFoundError_ReturnsNotFound()
    {
        // Setup
        Error err = new NotFoundError("Error");

        _mock.Setup(s => s.Create(It.IsAny<LocationRequest>()))
            .Returns(Result.Failure<LocationResponse>(err))
            .Verifiable();

        // Given
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        IActionResult response = controller.Create(It.IsAny<LocationRequest>());

        // Then
        var result = Assert.IsType<NotFoundObjectResult>(response);
        Assert.Equal(err, result.Value);
        _mock.Verify();
    }

    [Fact]
    public void UpdateByID_NotFoundError_ReturnsNotFound()
    {
        // Setup
        Error putErr = new NotFoundError("Error");
        Error postErr = new NotFoundError("Error");

        _mock.Setup(s => s.UpdateByID(It.IsAny<Guid>(), It.IsAny<LocationRequest>()))
            .Returns(Result.Failure<LocationResponse>(putErr))
            .Verifiable();

        _mock.Setup(s => s.Create(It.IsAny<LocationRequest>()))
            .Returns(Result.Failure<LocationResponse>(postErr))
            .Verifiable();

        // Given
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        IActionResult response = controller.Update(It.IsAny<Guid>(), It.IsAny<LocationRequest>());

        // Then
        var result = Assert.IsType<NotFoundObjectResult>(response);
        Assert.Equal(postErr, result.Value);
        _mock.Verify();
    }

    [Fact]
    public void UpdateByID_ConflictError_ReturnsConflict()
    {
        // Setup
        Error putErr = new ConflictError("Error");

        _mock.Setup(s => s.UpdateByID(It.IsAny<Guid>(), It.IsAny<LocationRequest>()))
            .Returns(Result.Failure<LocationResponse>(putErr))
            .Verifiable();

        // Given
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        IActionResult response = controller.Update(It.IsAny<Guid>(), It.IsAny<LocationRequest>());

        // Then
        var result = Assert.IsType<ConflictObjectResult>(response);
        Assert.Equal(putErr, result.Value);
        _mock.Verify();
    }

    [Fact]
    public void UpdateByID_LogicError_ReturnsBadRequest()
    {
        // Setup
        Error putErr = new LogicError("Error");

        _mock.Setup(s => s.UpdateByID(It.IsAny<Guid>(), It.IsAny<LocationRequest>()))
            .Returns(Result.Failure<LocationResponse>(putErr))
            .Verifiable();

        // Given
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        IActionResult response = controller.Update(It.IsAny<Guid>(), It.IsAny<LocationRequest>());

        // Then
        var result = Assert.IsType<BadRequestObjectResult>(response);
        Assert.Equal(putErr, result.Value);
        _mock.Verify();
    }

    [Fact]
    public void Delete_Success_ReturnsNoContent()
    {
        // Setup
        _mock.Setup(s => s.DeleteByID(It.IsAny<Guid>()))
            .Returns(true)
            .Verifiable();

        // Given
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        IActionResult response = controller.DeleteByID(It.IsAny<Guid>());

        // Then
        Assert.IsType<NoContentResult>(response);
        _mock.Verify();
    }

    [Fact]
    public void Delete_Fail_ReturnsNotFound()
    {
        // Setup
        _mock.Setup(s => s.DeleteByID(It.IsAny<Guid>()))
            .Returns(false)
            .Verifiable();

        // Given
        LocationsController controller = new LocationsController(_mock.Object);

        // When
        IActionResult response = controller.DeleteByID(It.IsAny<Guid>());

        // Then
        var result = Assert.IsType<NotFoundObjectResult>(response);
        Assert.IsType<NotFoundError>(result.Value);
        _mock.Verify();
    }
}