namespace UnitTests;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Models;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using Moq;

using static API.Factories.ItemPackagingFactory;

public class ItemPackagingsControllerTests
{
    private readonly Mock<IItemPackagingService> _packagings = new Mock<IItemPackagingService>();
    private readonly Mock<IItemService> _items = new Mock<IItemService>();

    [Fact]
    public void GetAll_ReturnsAllPackagings()
    {
        // Given
        ICollection<ItemPackagingResponse> packagings = [
            ToResponse(Single),
            ToResponse(Multipack)
        ];

        _packagings.Setup(p => p.GetAll()).Returns(packagings);

        ItemPackagingsController ctr = new ItemPackagingsController(_packagings.Object, _items.Object);

        // When
        IActionResult response = ctr.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response);
        Assert.Equal(packagings, httpResponse.Value);
    }

    [Fact]
    public void GetAll_NoPackagings_ReturnsEmptyArray()
    {
        // Given
        _packagings.Setup(p => p.GetAll()).Returns([]);

        ItemPackagingsController ctr = new ItemPackagingsController(_packagings.Object, _items.Object);

        // When
        IActionResult response = ctr.GetAll();

        // Then
        Assert.IsType<NoContentResult>(response);
    }

    [Fact]
    public void GetByID_PackageFound_ReturnsOk()
    {
        // Given
        ItemPackagingResponse packaging = ToResponse(Single);
        int id = packaging.ID;
        _packagings.Setup(p => p.GetByID(id)).Returns(packaging);

        ItemPackagingsController ctr = new ItemPackagingsController(_packagings.Object, _items.Object);

        // When
        IActionResult result = ctr.GetByID(id);

        // Then
        OkObjectResult response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(packaging, response.Value);
    }

    [Fact]
    public void GetByID_NoPackaging_ReturnsNotFoundWithError()
    {
        // Given
        int id = -1;
        _packagings.Setup(p => p.GetByID(id)).Returns((ItemPackagingResponse?)null);

        ItemPackagingsController ctr = new ItemPackagingsController(_packagings.Object, _items.Object);

        // When
        IActionResult result = ctr.GetByID(id);

        // Then
        NotFoundObjectResult response = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(response.Value);
    }
}
