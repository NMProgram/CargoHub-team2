namespace UnitTests;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using Moq;

public class ItemControllerTests
{
    private readonly Mock<IItemService> _mock = new Mock<IItemService>();

    [Fact]
    public void GetAll_Items_ReturnsOKWithItems()
    {
        // Given
        ICollection<ItemResponse> exp = [
            ItemFactory.ToResponse(ItemFactory.SummerSprinkles),
            ItemFactory.ToResponse(ItemFactory.KhaKaiSoep)
        ];
        _mock.Setup(i => i.GetAll()).Returns(exp);
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        IActionResult response = ctr.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response);
        Assert.Equal(exp, httpResponse.Value);
    }

    [Fact]
    public void GetAll_NoItems_ReturnsNoContent()
    {
        // Given
        _mock.Setup(i => i.GetAll()).Returns([]);
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        IActionResult response = ctr.GetAll();

        // Then
        Assert.IsType<NoContentResult>(response);
    }

    [Fact]
    public void GetByID_Found_ReturnsOKWithItem()
    {
        // Given
        int id = It.IsAny<int>();
        ItemResponse exp = ItemFactory.ToResponse(ItemFactory.KhaKaiSoep);
        _mock.Setup(i => i.GetByID(id)).Returns(exp);
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        IActionResult response = ctr.GetByID(id);

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response);
        ItemResponse result = Assert.IsType<ItemResponse>(httpResponse.Value);
        Assert.Equal(exp, result);
    }

    [Fact]
    public void GetByID_NotFound_ReturnsNotFound()
    {
        // Given
        _mock.Setup(i => i.GetByID(It.IsAny<int>())).Returns((ItemResponse?)null);
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        IActionResult response = ctr.GetByID(It.IsAny<int>());

        // Then
        Assert.IsType<NotFoundObjectResult>(response);
    }

    [Fact]
    public void GetByAssortment_FoundItems_ReturnsOK()
    {
        // Setup
        int id = 1;
        ItemResponse[] items = [
            ItemFactory.ToResponse(ItemFactory.KhaKaiSoep), 
            ItemFactory.ToResponse(ItemFactory.SummerSprinkles)
        ];
        _mock.Setup(i => i.GetByAssortment(id)).Returns(items);

        // Given
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        IActionResult result = ctr.GetAll(id);

        // Then
        OkObjectResult response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(items, response.Value);
    }

    [Fact]
    public void GetByAssortment_NoItems_ReturnsNotFound()
    {
        // Setup
        int assortmentID = -1;
        _mock.Setup(i => i.GetByAssortment(assortmentID)).Returns([]);

        // Given
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        IActionResult result = ctr.GetAll(assortmentID);

        // Then
        Assert.IsType<NoContentResult>(result);
    }
}
