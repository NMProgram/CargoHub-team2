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
}