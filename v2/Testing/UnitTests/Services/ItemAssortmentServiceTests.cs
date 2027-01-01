namespace UnitTests.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Bogoware.Monads;

using Moq;

public class ItemAssortmentServiceTests
{
    private readonly Mock<IRepository<ItemAssortment>> _mock = new Mock<IRepository<ItemAssortment>>();

    [Fact]
    public void GetAll_WithAssortments_ReturnsAssortments()
    {
        // Given
        ItemAssortment[] exp = [ItemAssortmentFactory.GroenteEnFruit, ItemAssortmentFactory.BroodEnGebak];
        _mock.Setup(ass => ass.FindAll()).Returns(exp);
        ItemAssortmentService service = new ItemAssortmentService(_mock.Object);

        // When
        ICollection<ItemAssortmentResponse> result = service.GetAll();

        // Then
        Assert.Equal(exp.Select(ItemAssortmentFactory.ToResponse), result);
    }

    [Fact]
    public void GetAll_NoAssortments_ReturnsEmptyArray()
    {
        // Given
        _mock.Setup(ass => ass.FindAll()).Returns([]);
        ItemAssortmentService service = new ItemAssortmentService(_mock.Object);

        // When
        ICollection<ItemAssortmentResponse> result = service.GetAll();

        // Then
        Assert.Empty(result);
    }

    [Fact]
    public void GetByID_Found_ReturnsAssortmentWithID()
    {
        // Given
        Guid id = Guid.NewGuid();
        _mock.Setup(ass => ass.FindFirst(ass => ass.ID == id)).Returns(new ItemAssortment { ID = id });
        ItemAssortmentService service = new ItemAssortmentService(_mock.Object);

        // When
        Maybe<ItemAssortmentResponse> result = service.GetByID(id);

        // Then
        Assert.NotNull(result.Value);
        Assert.Equal(id, result.Value.ID);
    }

    [Fact]
    public void GetByID_NotFound_ReturnsNull()
    {
        // Given
        Guid id = Guid.NewGuid();
        _mock.Setup(ass => ass.FindFirst(ass => ass.ID == id)).Returns((ItemAssortment?)null);
        ItemAssortmentService service = new ItemAssortmentService(_mock.Object);

        // When
        Maybe<ItemAssortmentResponse> result = service.GetByID(id);

        // Then
        Assert.True(result.IsNone);
    }
}