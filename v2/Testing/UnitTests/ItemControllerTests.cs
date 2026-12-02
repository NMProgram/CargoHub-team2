using API.Controllers;
using API.Models;
using API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTests;

public class ItemControllerTests
{
    private readonly Mock<IItemService> _mock = new Mock<IItemService>();

    [Fact]
    public void GetAll_Items_ReturnsOKWithItems()
    {
        // Given
        ICollection<Item> items = [new Item { ID = 1 }, new Item { ID = 2 }];
        _mock.Setup(i => i.GetAll()).Returns(items);
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        ActionResult<Item> response = ctr.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(items, httpResponse.Value);
    }

    [Fact]
    public void GetAll_NoItems_ReturnsNoContent()
    {
        // Given
        _mock.Setup(i => i.GetAll()).Returns([]);
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        ActionResult<Item> response = ctr.GetAll();

        // Then
        Assert.IsType<NoContentResult>(response.Result);
    }

    [Fact]
    public void GetByID_Found_ReturnsOKWithItem()
    {
        // Given
        int id = It.IsAny<int>();
        _mock.Setup(i => i.GetByID(id)).Returns(new Item { ID = id });
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        ActionResult<Item> response = ctr.GetByID(id);

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response.Result);
        Item result = Assert.IsType<Item>(httpResponse.Value);
        Assert.Equal(id, result.ID);
    }

    [Fact]
    public void GetByID_NotFound_ReturnsNotFound()
    {
        // Given
        _mock.Setup(i => i.GetByID(It.IsAny<int>())).Returns((Item?)null);
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        ActionResult<Item> response = ctr.GetByID(It.IsAny<int>());

        // Then
        Assert.IsType<NotFoundResult>(response.Result);
    }
}