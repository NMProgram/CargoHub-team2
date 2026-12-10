namespace UnitTests;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Models;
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
        ItemPreservationsController ctr = new ItemPreservationsController(_mock.Object);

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
        ItemPreservationsController ctr = new ItemPreservationsController(_mock.Object);

        // When
        IActionResult result = ctr.GetAll();

        // Then
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void GetByID_Found_ReturnsOkWithPreservation()
    {
        // Given
        int id = 1;
        ItemPreservationResponse exp = ItemPreservationFactory.ToResponse(new ItemPreservation { ID = id });
        _mock.Setup(pres => pres.GetByID(id)).Returns(exp);
        ItemPreservationsController ctr = new ItemPreservationsController(_mock.Object);

        // When
        IActionResult result = ctr.GetByID(id);

        // Then
        OkObjectResult response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(exp, response.Value);
    }

    [Fact]
    public void GetByID_NotFound_ReturnsNotFoundWithError()
    {
        // Given
        int id = -1;
        _mock.Setup(pres => pres.GetByID(id)).Returns((ItemPreservationResponse?)null);
        ItemPreservationsController ctr = new ItemPreservationsController(_mock.Object);

        // When
        IActionResult result = ctr.GetByID(id);

        // Then
        Assert.IsType<NotFoundObjectResult>(result);
    }
}