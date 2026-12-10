namespace UnitTests;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Moq;

using static API.Factories.ItemPreservationFactory;

public class ItemPreservationServiceTests
{
    private readonly Mock<IRepository<ItemPreservation>> _mock = new Mock<IRepository<ItemPreservation>>();

    [Fact]
    public void GetAll_WithPreservations_ReturnsPreservations()
    {
        // Given
        ItemPreservation[] expected = [Vers, Houdbaar];
        _mock.Setup(r => r.FindAll()).Returns(expected);
        IItemPreservationService service = new ItemPreservationService(_mock.Object);

        // When
        ICollection<ItemPreservationResponse> results = service.GetAll();

        // Then
        Assert.Equal(expected.Select(ToResponse), results);
    }

    [Fact]
    public void GetAll_NoPreservations_ReturnsEmptyArray()
    {
        // Given
        _mock.Setup(r => r.FindAll()).Returns([]);
        IItemPreservationService service = new ItemPreservationService(_mock.Object);

        // When
        ICollection<ItemPreservationResponse> results = service.GetAll();

        // Then
        Assert.Empty(results);
    }

    [Fact]
    public void GetByID_Found_ReturnsPreservationWithID()
    {
        // Given
        int id = 1;
        _mock.Setup(r => r.FindFirst(pres => pres.ID == id)).Returns(new ItemPreservation { ID = id });
        IItemPreservationService service = new ItemPreservationService(_mock.Object);

        // When
        ItemPreservationResponse? result = service.GetByID(id);

        // Then
        Assert.NotNull(result);
        Assert.Equal(id, result.ID);
    }

    [Fact]
    public void GetByID_NotFound_ReturnsNull()
    {
        // Given
        int id = -1;
        _mock.Setup(r => r.FindFirst(pres => pres.ID == id)).Returns((ItemPreservation?)null);
        IItemPreservationService service = new ItemPreservationService(_mock.Object);

        // When
        ItemPreservationResponse? result = service.GetByID(id);

        // Then
        Assert.Null(result);
    }
}