namespace UnitTests.Controllers;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using Moq;

public class ItemPackagingsControllerTests
{
    private readonly Mock<IItemPackagingService> _packagings = new Mock<IItemPackagingService>();
    private readonly Mock<IItemService> _items = new Mock<IItemService>();

    [Fact]
    public void GetAll_ReturnsAllPackagings()
    {
        // Given
        ICollection<ItemPackagingResponse> packagings = [
            ItemPackagingFactory.ToResponse(ItemPackagingFactory.Single),
            ItemPackagingFactory.ToResponse(ItemPackagingFactory.Multipack)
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
        ItemPackagingResponse packaging = ItemPackagingFactory.ToResponse(ItemPackagingFactory.Single);
        Guid id = packaging.ID;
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
        Guid id = Guid.NewGuid();
        _packagings.Setup(p => p.GetByID(id)).Returns((ItemPackagingResponse?)null);

        ItemPackagingsController ctr = new ItemPackagingsController(_packagings.Object, _items.Object);

        // When
        IActionResult result = ctr.GetByID(id);

        // Then
        NotFoundObjectResult response = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(response.Value);
    }

    [Fact]
    public void GetItemsWithPackaging_PackagingFoundWithItems_ReturnsOk()
    {
        // Setup
        ItemPackagingResponse packaging = ItemPackagingFactory.ToResponse(ItemPackagingFactory.Single);
        Guid id = packaging.ID;
        _packagings.Setup(p => p.GetByID(id)).Returns(packaging);

        ItemResponse[] items = [
            ItemFactory.ToResponse(ItemFactory.SummerSprinkles),
            ItemFactory.ToResponse(ItemFactory.KhaKaiSoep)
        ];
        _items.Setup(i => i.GetByPackaging(id)).Returns(items);

        // Given
        ItemPackagingsController ctr = new ItemPackagingsController(_packagings.Object, _items.Object);

        // When
        IActionResult result = ctr.GetItemsWithPackaging(id);

        // Then
        OkObjectResult response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(items, response.Value);
    }

    [Fact]
    public void GetItemsWithPackaging_PackagingNotFound_ReturnsNotFoundWithError()
    {
        // Setup
        Guid id = Guid.NewGuid();
        _packagings.Setup(p => p.GetByID(id)).Returns((ItemPackagingResponse?)null);

        ItemResponse[] items = [
            ItemFactory.ToResponse(ItemFactory.SummerSprinkles),
            ItemFactory.ToResponse(ItemFactory.KhaKaiSoep)
        ];
        _items.Setup(i => i.GetByPackaging(id)).Returns(items);

        // Given
        ItemPackagingsController ctr = new ItemPackagingsController(_packagings.Object, _items.Object);

        // When
        IActionResult result = ctr.GetItemsWithPackaging(id);

        // Then
        NotFoundObjectResult response = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(response.Value);
        _items.Verify(i => i.GetByPackaging(id), Times.Never());
    }

    [Fact]
    public void GetItemsWithPackaging_PackagingWithNoItems_ReturnsNoContent()
    {
        // Setup
        ItemPackagingResponse packaging = ItemPackagingFactory.ToResponse(ItemPackagingFactory.Single);
        Guid id = packaging.ID;
        _packagings.Setup(p => p.GetByID(id)).Returns(packaging);

        _items.Setup(i => i.GetByPackaging(id)).Returns([]);

        // Given
        ItemPackagingsController ctr = new ItemPackagingsController(_packagings.Object, _items.Object);

        // When
        IActionResult result = ctr.GetItemsWithPackaging(id);

        // Then
        NoContentResult response = Assert.IsType<NoContentResult>(result);
    }
}
