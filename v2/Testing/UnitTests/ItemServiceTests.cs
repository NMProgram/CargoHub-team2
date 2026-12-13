namespace UnitTests;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Moq;

public class ItemServiceTests
{
    private readonly Mock<IRepository<Item>> _mock = new Mock<IRepository<Item>>();

    [Fact]
    public void GetAll_Items_ReturnsAllItems()
    {
        // Given
        Item[] expected = [ItemFactory.SummerSprinkles, ItemFactory.KhaKaiSoep];
        _mock.Setup(r => r.FindAll(i => i.Assortment)).Returns(expected);
        ItemService service = new ItemService(_mock.Object);

        // When
        ItemResponse[] results = [.. service.GetAll()];

        // Then
        Assert.Equal(expected.Select(ItemFactory.ToResponse), results);
    }

    [Fact]
    public void GetAll_NoItems_ReturnsEmptyArray()
    {
        // Given
        _mock.Setup(r => r.FindAll(i => i.Assortment)).Returns([]);
        ItemService service = new ItemService(_mock.Object);

        // When
        ICollection<ItemResponse> results = service.GetAll();

        // Then
        Assert.Empty(results);
    }

    [Fact]
    public void GetByID_Found_ReturnsItemWithID()
    {
        // Given
        int id = 1;
        _mock.Setup(r => r.FindFirst(item => item.ID == id, i => i.Assortment)).Returns(new Item { ID = id });
        ItemService service = new ItemService(_mock.Object);

        // When
        ItemResponse? result = service.GetByID(id);

        // Then
        Assert.NotNull(result);
        Assert.Equal(id, result.ID);
    }

    [Fact]
    public void GetByID_NotFound_ReturnsNull()
    {
        // Given
        int id = 1;
        _mock.Setup(r => r.FindFirst(item => item.ID == id, i => i.Assortment)).Returns((Item?)null);
        ItemService service = new ItemService(_mock.Object);

        // When
        ItemResponse? result = service.GetByID(id);

        // Then
        Assert.Null(result);
    }
}
