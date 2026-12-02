using API.Models;
using API.Repositories;
using Moq;
using API.Services;

namespace UnitTests;

public class ItemServiceTests
{
    private readonly Mock<IRepository<Item>> _mock = new Mock<IRepository<Item>>();

    [Fact]
    public void GetAll_Items_ReturnsAllItems()
    {
        // Given
        Item[] expected = [new Item { ID = 1 }, new Item { ID = 2 }];
        _mock.Setup(r => r.FindAll()).Returns(expected);
        ItemService service = new ItemService(_mock.Object);

        // When
        ICollection<Item> results = service.GetAll();

        // Then
        Assert.Equal(expected, results);
    }
}