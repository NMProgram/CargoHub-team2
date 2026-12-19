namespace UnitTests.Services;

using API.DTOs;
using API.Models;
using API.Repositories;
using API.Services;

using Bogoware.Monads;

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
        ItemPreservationService service = new ItemPreservationService(_mock.Object);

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
        ItemPreservationService service = new ItemPreservationService(_mock.Object);

        // When
        ICollection<ItemPreservationResponse> results = service.GetAll();

        // Then
        Assert.Empty(results);
    }

    [Fact]
    public void GetByID_Found_ReturnsPreservationWithID()
    {
        // Given
        Guid id = Guid.NewGuid();
        _mock.Setup(r => r.FindFirst(pres => pres.ID == id)).Returns(new ItemPreservation { ID = id });
        ItemPreservationService service = new ItemPreservationService(_mock.Object);

        // When
        Maybe<ItemPreservationResponse> result = service.GetByID(id);

        // Then
        Assert.NotNull(result.Value);
        Assert.Equal(id, result.Value.ID);
    }

    [Fact]
    public void GetByID_NotFound_ReturnsNull()
    {
        // Given
        Guid id = Guid.NewGuid();
        _mock.Setup(r => r.FindFirst(pres => pres.ID == id)).Returns((ItemPreservation?)null);
        ItemPreservationService service = new ItemPreservationService(_mock.Object);

        // When
        Maybe<ItemPreservationResponse> result = service.GetByID(id);

        // Then
        Assert.True(result.IsNone);
    }
}
