namespace UnitTests.Controllers;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Models;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using Moq;

public class ItemPreservationsControllerTests
{
    private readonly Mock<IItemPreservationService> _preservations = new Mock<IItemPreservationService>();
    private readonly Mock<IItemService> _items = new Mock<IItemService>();

    [Fact]
    public void GetAll_AnyPreservations_ReturnsOkWithPreservations()
    {
        // Given
        ItemPreservationResponse[] expected = [
            ItemPreservationFactory.ToResponse(ItemPreservationFactory.Houdbaar),
            ItemPreservationFactory.ToResponse(ItemPreservationFactory.Diepvries)
        ];
        _preservations.Setup(pres => pres.GetAll()).Returns(expected);
        ItemPreservationsController ctr = new ItemPreservationsController(_preservations.Object, _items.Object);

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
        _preservations.Setup(pres => pres.GetAll()).Returns([]);
        ItemPreservationsController ctr = new ItemPreservationsController(_preservations.Object, _items.Object);

        // When
        IActionResult result = ctr.GetAll();

        // Then
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void GetByID_Found_ReturnsOkWithPreservation()
    {
        // Given
        Guid id = Guid.NewGuid();
        ItemPreservationResponse exp = ItemPreservationFactory.ToResponse(new ItemPreservation { ID = id });
        _preservations.Setup(pres => pres.GetByID(id)).Returns(exp);
        ItemPreservationsController ctr = new ItemPreservationsController(_preservations.Object, _items.Object);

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
        Guid id = Guid.NewGuid();
        _preservations.Setup(pres => pres.GetByID(id)).Returns((ItemPreservationResponse?)null);
        ItemPreservationsController ctr = new ItemPreservationsController(_preservations.Object, _items.Object);

        // When
        IActionResult result = ctr.GetByID(id);

        // Then
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public void GetItemsWithPreservation_PreservationWithItemsFound_ReturnsOk()
    {
        // Setup
        ItemPreservationResponse preservation = ItemPreservationFactory.ToResponse(ItemPreservationFactory.Diepvries);
        Guid id = preservation.ID;
        _preservations.Setup(p => p.GetByID(id)).Returns(preservation);

        ItemResponse[] items = [
            ItemFactory.ToResponse(ItemFactory.KhaKaiSoep),
            ItemFactory.ToResponse(ItemFactory.SummerSprinkles)
        ];
        _items.Setup(pres => pres.GetByPreservation(id)).Returns(items);

        // Given
        ItemPreservationsController ctr = new ItemPreservationsController(_preservations.Object, _items.Object);

        // When
        IActionResult result = ctr.GetItemsWithPreservation(id);

        // Then
        OkObjectResult response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(items, response.Value);
    }

    [Fact]
    public void GetItemsWithPreservation_PreservationNotFound_ReturnsNotFoundWithError()
    {
        // Setup
        Guid id = It.IsAny<Guid>();
        _preservations.Setup(p => p.GetByID(id)).Returns((ItemPreservationResponse?)null);

        ItemResponse[] items = [
            ItemFactory.ToResponse(ItemFactory.KhaKaiSoep),
            ItemFactory.ToResponse(ItemFactory.SummerSprinkles)
        ];
        _items.Setup(i => i.GetByPreservation(id)).Returns(items);

        // Given
        ItemPreservationsController ctr = new ItemPreservationsController(_preservations.Object, _items.Object);

        // When
        IActionResult result = ctr.GetItemsWithPreservation(id);

        // Then
        NotFoundObjectResult response = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(response.Value);
        _items.Verify(i => i.GetByPreservation(id), Times.Never());
    }

    [Fact]
    public void GetItemsWithPreservation_PreservationWithNoItems_ReturnsNoContent()
    {
        // Setup
        ItemPreservationResponse preservation = ItemPreservationFactory.ToResponse(ItemPreservationFactory.Houdbaar);
        Guid id = preservation.ID;
        _preservations.Setup(p => p.GetByID(id)).Returns(preservation);

        _items.Setup(i => i.GetByPreservation(id)).Returns([]);

        // Given
        ItemPreservationsController ctr = new ItemPreservationsController(_preservations.Object, _items.Object);

        // When
        IActionResult result = ctr.GetItemsWithPreservation(id);

        // Then
        Assert.IsType<NoContentResult>(result);
    }
}