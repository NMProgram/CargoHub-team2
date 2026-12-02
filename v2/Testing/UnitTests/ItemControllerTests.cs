using API.Controllers;
using API.DTOs;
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
        ICollection<ItemResponse> exp = [
            new ItemResponse { ID = 1, Description = "Es dolor" },
            new ItemResponse { ID = 2, Description = "Lorem ipsum" }
        ];
        _mock.Setup(i => i.GetAll()).Returns(exp);
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        ActionResult<ItemResponse> response = ctr.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(exp, httpResponse.Value);
    }

    [Fact]
    public void GetAll_NoItems_ReturnsNoContent()
    {
        // Given
        _mock.Setup(i => i.GetAll()).Returns([]);
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        ActionResult<ItemResponse> response = ctr.GetAll();

        // Then
        Assert.IsType<NoContentResult>(response.Result);
    }

    [Fact]
    public void GetByID_Found_ReturnsOKWithItem()
    {
        // Given
        int id = It.IsAny<int>();
        ItemResponse exp = new ItemResponse { ID = id, Description = "Lorem ipsum" };
        _mock.Setup(i => i.GetByID(id)).Returns(exp);
        ItemsController ctr = new ItemsController(_mock.Object);

        // When
        ActionResult<ItemResponse> response = ctr.GetByID(id);

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response.Result);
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
        ActionResult<ItemResponse> response = ctr.GetByID(It.IsAny<int>());

        // Then
        Assert.IsType<NotFoundObjectResult>(response.Result);
    }
}