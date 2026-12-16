namespace UnitTests.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Bogoware.Monads;

using Moq;

public class ItemServiceTests
{
    private readonly Mock<IRepository<Item>> _mock = new Mock<IRepository<Item>>();

    [Fact]
    public void GetAll_Items_ReturnsAllItems()
    {
        // Given
        Item[] expected = [ItemFactory.SummerSprinkles, ItemFactory.KhaKaiSoep];
        _mock.Setup(r => r.FindAll(i => i.Assortment, i => i.Packaging, i => i.Preservation)).Returns(expected);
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
        _mock.Setup(r => r.FindAll(i => i.Assortment, i => i.Packaging, i => i.Preservation)).Returns([]);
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
        Item item = ItemFactory.KhaKaiSoep;
        int id = item.ID;
        _mock.Setup(r => r.FindFirst(item => item.ID == id, i => i.Assortment, i => i.Packaging, i => i.Preservation)).Returns(item);
        ItemService service = new ItemService(_mock.Object);

        // When
        Maybe<ItemResponse> result = service.GetByID(id);

        // Then
        Assert.NotNull(result.Value);
        Assert.Equal(id, result.Value.ID);
    }

    [Fact]
    public void GetByID_NotFound_ReturnsNull()
    {
        // Given
        int id = 1;
        _mock.Setup(r => r.FindFirst(item => item.ID == id, i => i.Assortment, i => i.Packaging, i => i.Preservation)).Returns((Item?)null);
        ItemService service = new ItemService(_mock.Object);

        // When
        Maybe<ItemResponse> result = service.GetByID(id);

        // Then
        Assert.True(result.IsNone);
    }

    [Fact]
    public void GetByAssortment_AssortmentFoundWithItems_ReturnsItems()
    {
        // Setup
        ItemAssortment assortment = ItemAssortmentFactory.BierEnWijn;
        int assortmentID = assortment.ID;
        Item[] items = [ItemFactory.KhaKaiSoep, ItemFactory.SummerSprinkles];
        _mock.Setup(r => r.FindMany(i => i.AssortmentID == assortmentID, i => i.Assortment, i => i.Packaging, i => i.Preservation)).Returns(items);

        // Given
        ItemService service = new ItemService(_mock.Object);

        // When
        ICollection<ItemResponse> found = service.GetByAssortment(assortmentID);

        // Then
        Assert.Equal(items.Select(ItemFactory.ToResponse), found);
    }

    [Fact]
    public void GetByAssortment_NotFound_ReturnsEmptyArray()
    {
        // Setup
        int id = -1;
        _mock.Setup(r => r.FindMany(i => i.AssortmentID == id, i => i.Assortment, i => i.Packaging, i => i.Preservation)).Returns([]);

        // Given
        ItemService service = new ItemService(_mock.Object);

        // When
        ICollection<ItemResponse> found = service.GetByAssortment(id);

        // Then
        Assert.Empty(found);
    }

    [Fact]
    public void GetByPackaging_PackagingFoundWithItems_ReturnsItems()
    {
        // Setup
        ItemPackaging assortment = ItemPackagingFactory.Multipack;
        int packagingID = assortment.ID;
        Item[] items = [ItemFactory.KhaKaiSoep, ItemFactory.SummerSprinkles];
        _mock.Setup(r => r.FindMany(i => i.PackagingID == packagingID, i => i.Assortment, i => i.Packaging, i => i.Preservation)).Returns(items);

        // Given
        ItemService service = new ItemService(_mock.Object);

        // When
        ICollection<ItemResponse> found = service.GetByPackaging(packagingID);

        // Then
        Assert.Equal(items.Select(ItemFactory.ToResponse), found);
    }

    [Fact]
    public void GetByPackaging_NotFound_ReturnsEmptyArray()
    {
        // Setup
        int id = -1;
        _mock.Setup(r => r.FindMany(i => i.PackagingID == id, i => i.Assortment, i => i.Packaging, i => i.Preservation)).Returns([]);

        // Given
        ItemService service = new ItemService(_mock.Object);

        // When
        ICollection<ItemResponse> found = service.GetByPackaging(id);

        // Then
        Assert.Empty(found);
    }

    [Fact]
    public void GetByPreservation_AnyItems_ReturnsItemsWithPreservation()
    {
        // Setup
        int id = It.IsAny<int>();
        Item[] items = [ItemFactory.KhaKaiSoep, ItemFactory.SummerSprinkles];
        _mock.Setup(r => r.FindMany(i => i.PreservationID == id,
            i => i.Assortment, i => i.Packaging, i => i.Preservation)).Returns(items);

        // Given
        ItemService service = new ItemService(_mock.Object);

        // When
        ICollection<ItemResponse> results = service.GetByPreservation(id);

        // Then
        Assert.Equal(items.Select(ItemFactory.ToResponse), results);
    }

    [Fact]
    public void GetByPreservation_NoItems_ReturnsEmptyArray()
    {
        // Setup
        int id = It.IsAny<int>();
        _mock.Setup(r => r.FindMany(i => i.PreservationID == id,
            i => i.Assortment, i => i.Packaging, i => i.Preservation)).Returns([]);

        // Given
        ItemService service = new ItemService(_mock.Object);

        // When
        ICollection<ItemResponse> results = service.GetByPreservation(id);

        // Then
        Assert.Empty(results);
    }
}
