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
}