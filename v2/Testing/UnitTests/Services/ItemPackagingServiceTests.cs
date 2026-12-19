namespace UnitTests.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Bogoware.Monads;

using Moq;

public class ItemPackagingServiceTests
{
    private readonly Mock<IRepository<ItemPackaging>> _mock = new Mock<IRepository<ItemPackaging>>();

    [Fact]
    public void GetAll_ReturnsAllPackagings()
    {
        // Given
        ItemPackaging[] packagings = [
            ItemPackagingFactory.Single,
            ItemPackagingFactory.Multipack
        ];
        _mock.Setup(r => r.FindAll()).Returns(packagings);
        ItemPackagingService service = new ItemPackagingService(_mock.Object);

        // When
        ICollection<ItemPackagingResponse> result = service.GetAll();

        // Then
        Assert.Equal(packagings.Select(ItemPackagingFactory.ToResponse), result);
    }

    [Fact]
    public void GetAll_NoPackages_ReturnsEmptyArray()
    {
        // Given
        _mock.Setup(r => r.FindAll()).Returns([]);
        ItemPackagingService service = new ItemPackagingService(_mock.Object);

        // When
        ICollection<ItemPackagingResponse> result = service.GetAll();

        // Then
        Assert.Empty(result);
    }

    [Fact]
    public void GetByID_Found_ReturnsPackageWithID()
    {
        // Given
        ItemPackaging packaging = ItemPackagingFactory.Single;
        Guid id = packaging.ID;
        _mock.Setup(r => r.FindFirst(p => p.ID == id)).Returns(packaging);
        ItemPackagingService service = new ItemPackagingService(_mock.Object);

        // When
        Maybe<ItemPackagingResponse> found = service.GetByID(id);

        // Then
        Assert.NotNull(found.Value);
        Assert.Equal(id, found.Value.ID);
    }

    [Fact]
    public void GetByID_NotFound_ReturnsNull()
    {
        // Given
        Guid id = Guid.NewGuid();
        _mock.Setup(r => r.FindFirst(p => p.ID == id)).Returns((ItemPackaging?)null);
        ItemPackagingService service = new ItemPackagingService(_mock.Object);

        // When
        Maybe<ItemPackagingResponse> found = service.GetByID(id);

        // Then
        Assert.True(found.IsNone);
    }
}
