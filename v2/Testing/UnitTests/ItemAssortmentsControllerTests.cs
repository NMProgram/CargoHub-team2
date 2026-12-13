namespace UnitTests;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using Moq;

public class ItemAssortmentsControllerTests
{
    private readonly Mock<IItemAssortmentService> _mock = new Mock<IItemAssortmentService>();

    [Fact]
    public void GetAll_AnyAssortments_ReturnsOkWithAssortments()
    {
        // Given
        ItemAssortmentResponse[] exp = [
            ItemAssortmentFactory.ToResponse(ItemAssortmentFactory.BierEnWijn),
            ItemAssortmentFactory.ToResponse(ItemAssortmentFactory.GroenteEnFruit)
        ];
        _mock.Setup(ass => ass.GetAll()).Returns(exp);
        ItemAssortmentsController ctr = new ItemAssortmentsController(_mock.Object);

        // When
        IActionResult result = ctr.GetAll();

        // Then
        OkObjectResult response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(exp, response.Value);
    }

    [Fact]
    public void GetAll_NoAssortments_ReturnsNoContent()
    {
        // Given
        _mock.Setup(ass => ass.GetAll()).Returns([]);
        ItemAssortmentsController ctr = new ItemAssortmentsController(_mock.Object);

        // When
        IActionResult result = ctr.GetAll();

        // Then
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void GetByID_Found_ReturnsOkWithAssortment()
    {
        // Given
        int id = 1;
        ItemAssortmentResponse exp = ItemAssortmentFactory.ToResponse(ItemAssortmentFactory.GroenteEnFruit);
        _mock.Setup(ass => ass.GetByID(id)).Returns(exp);
        ItemAssortmentsController ctr = new ItemAssortmentsController(_mock.Object);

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
        _mock.Setup(ass => ass.GetByID(id)).Returns((ItemAssortmentResponse?)null);
        ItemAssortmentsController ctr = new ItemAssortmentsController(_mock.Object);

        // When
        IActionResult result = ctr.GetByID(id);

        // Then
        Assert.IsType<NotFoundObjectResult>(result);
        Assert.Fail();
    }
}