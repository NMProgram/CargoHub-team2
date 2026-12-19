namespace UnitTests.Controllers;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using Moq;

public class ItemAssortmentsControllerTests
{
    private readonly Mock<IItemAssortmentService> _assortments = new Mock<IItemAssortmentService>();
    private readonly Mock<IItemService> _items = new Mock<IItemService>();

    [Fact]
    public void GetAll_AnyAssortments_ReturnsOkWithAssortments()
    {
        // Given
        ItemAssortmentResponse[] exp = [
            ItemAssortmentFactory.ToResponse(ItemAssortmentFactory.BierEnWijn),
            ItemAssortmentFactory.ToResponse(ItemAssortmentFactory.GroenteEnFruit)
        ];
        _assortments.Setup(ass => ass.GetAll()).Returns(exp);
        ItemAssortmentsController ctr = new ItemAssortmentsController(_assortments.Object, _items.Object);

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
        _assortments.Setup(ass => ass.GetAll()).Returns([]);
        ItemAssortmentsController ctr = new ItemAssortmentsController(_assortments.Object, _items.Object);

        // When
        IActionResult result = ctr.GetAll();

        // Then
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void GetByID_Found_ReturnsOkWithAssortment()
    {
        // Given
        Guid id = Guid.NewGuid();
        ItemAssortmentResponse exp = ItemAssortmentFactory.ToResponse(ItemAssortmentFactory.GroenteEnFruit);
        _assortments.Setup(ass => ass.GetByID(id)).Returns(exp);
        ItemAssortmentsController ctr = new ItemAssortmentsController(_assortments.Object, _items.Object);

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
        _assortments.Setup(ass => ass.GetByID(id)).Returns((ItemAssortmentResponse?)null);
        ItemAssortmentsController ctr = new ItemAssortmentsController(_assortments.Object, _items.Object);

        // When
        IActionResult result = ctr.GetByID(id);

        // Then
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public void GetItemsWithAssortment_FoundWithItems_ReturnsOk()
    {
        // Setup
        ItemAssortmentResponse assortment = ItemAssortmentFactory.ToResponse(ItemAssortmentFactory.BierEnWijn);
        Guid id = assortment.ID;
        _assortments.Setup(a => a.GetByID(id)).Returns(assortment);

        ItemResponse[] items = [
            ItemFactory.ToResponse(ItemFactory.KhaKaiSoep),
            ItemFactory.ToResponse(ItemFactory.SummerSprinkles)
        ];
        _items.Setup(i => i.GetByAssortment(id)).Returns(items);

        // Given
        ItemAssortmentsController ctr = new ItemAssortmentsController(_assortments.Object, _items.Object);

        // When
        IActionResult result = ctr.GetItemsWithAssortment(id);

        // Then
        OkObjectResult response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(items, response.Value);
    }

    [Fact]
    public void GetItemsWithAssortment_NoAssortment_ReturnsNotFoundWithError()
    {
        // Setup
        Guid id = Guid.NewGuid();
        _assortments.Setup(a => a.GetByID(id)).Returns((ItemAssortmentResponse?)null);

        ItemResponse[] items = [
            ItemFactory.ToResponse(ItemFactory.KhaKaiSoep),
            ItemFactory.ToResponse(ItemFactory.SummerSprinkles)
        ];
        _items.Setup(i => i.GetByAssortment(id)).Returns(items);

        // Given
        ItemAssortmentsController ctr = new ItemAssortmentsController(_assortments.Object, _items.Object);

        // When
        IActionResult result = ctr.GetItemsWithAssortment(id);

        // Then
        NotFoundObjectResult response = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(response.Value);
        _items.Verify(i => i.GetByAssortment(id), Times.Never());
    }

    [Fact]
    public void GetItemsWithAssortment_NoFoundItems_ReturnsNoContent()
    {
        // Setup
        ItemAssortmentResponse assortment = ItemAssortmentFactory.ToResponse(ItemAssortmentFactory.BierEnWijn);
        Guid id = assortment.ID;
        _assortments.Setup(a => a.GetByID(id)).Returns(assortment);

        _items.Setup(i => i.GetByAssortment(id)).Returns([]);

        // Given
        ItemAssortmentsController ctr = new ItemAssortmentsController(_assortments.Object, _items.Object);

        // When
        IActionResult result = ctr.GetItemsWithAssortment(id);

        // Then
        Assert.IsType<NoContentResult>(result);
    }
}