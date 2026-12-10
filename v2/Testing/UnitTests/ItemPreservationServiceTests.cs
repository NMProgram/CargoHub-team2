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
}