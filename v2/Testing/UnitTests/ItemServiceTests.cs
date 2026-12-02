using API.Models;
using API.Repositories;
using Moq;
using API.Services;
using API.DTOs;
using API.Factories;

namespace UnitTests;

public class ItemServiceTests
{
    private readonly Mock<IRepository<Item>> _mock = new Mock<IRepository<Item>>();

    [Fact]
    public void GetAll2_Items_ReturnsAllItems()
    {
        // Given
        Item[] expected = [new Item { ID = 1 }, new Item { ID = 2 }];
        _mock.Setup(r => r.FindAll()).Returns(expected);
        ItemService service = new ItemService(_mock.Object);

        // When
        ItemResponse[] results = service.GetAll().ToArray();

        // Then
        Assert.Equal(expected.Select(ItemFactory.ToResponse), results);
    }

    [Fact]
    public void GetAll_NoItems_ReturnsEmptyArray()
    {
        // Given
        _mock.Setup(r => r.FindAll()).Returns([]);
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
        _mock.Setup(r => r.FindFirst(item => item.ID == id)).Returns(new Item { ID = id });
        ItemService service = new ItemService(_mock.Object);

        // When
        Item? result = service.GetByID(id);

        // Then
        Assert.NotNull(result);
        Assert.Equal(id, result.ID);
    }

    [Fact]
    public void GetByID_NotFound_ReturnsNull()
    {
        // Given
        int id = 1;
        _mock.Setup(r => r.FindFirst(item => item.ID == id)).Returns((Item?)null);
        ItemService service = new ItemService(_mock.Object);

        // When
        Item? result = service.GetByID(id);

        // Then
        Assert.Null(result);
    }

    [Fact]
    public void GetByID2_Found_ReturnsItemWithID()
    {
        // Given
        int id = 1;
        _mock.Setup(r => r.FindFirst(item => item.ID == id)).Returns(new Item { ID = id });
        ItemService service = new ItemService(_mock.Object);

        // When
        ItemResponse? result = service.GetByID2(id);

        // Then
        Assert.NotNull(result);
        Assert.Equal(id, result.ID);
    }

    [Fact]
    public void GetByID2_NotFound_ReturnsNull()
    {
        // Given
        int id = 1;
        _mock.Setup(r => r.FindFirst(item => item.ID == id)).Returns((Item?)null);
        ItemService service = new ItemService(_mock.Object);

        // When
        ItemResponse? result = service.GetByID2(id);

        // Then
        Assert.Null(result);
    }
}
