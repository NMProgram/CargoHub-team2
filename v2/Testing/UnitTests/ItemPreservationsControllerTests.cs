namespace UnitTests;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using Moq;

public class IItemPreservationsControllerTests
{
    private readonly Mock<IItemPreservationService> _mock = new Mock<IItemPreservationService>();

    [Fact]
    public void GetAll_AnyPreservations_ReturnsOkWithPreservations()
    {
        // Given
        ItemPreservationResponse[] expected = [
            ItemPreservationFactory.ToResponse(ItemPreservationFactory.Houdbaar),
            ItemPreservationFactory.ToResponse(ItemPreservationFactory.Diepvries)
        ];
        _mock.Setup(pres => pres.GetAll()).Returns(expected);
        IItemPreservationsController ctr = new ItemPreservationsController(_mock.Object);

        // When
        IActionResult result = ctr.GetAll();

        // Then
        OkObjectResult response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(expected, response.Value);
    }

    [Fact]
    public void GetAll_NoPreservations_ReturnsNoContent()
    {
        // Given
        _mock.Setup(pres => pres.GetAll()).Returns([]);
        IItemPreservationsController ctr = new ItemPreservationsController(_mock.Object);

        // When
        IActionResult result = ctr.GetAll();

        // Then
        Assert.IsType<NoContentResult>(result);
    }
}