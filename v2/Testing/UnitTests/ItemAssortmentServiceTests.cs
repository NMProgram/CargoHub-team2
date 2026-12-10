namespace UnitTests;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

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
}