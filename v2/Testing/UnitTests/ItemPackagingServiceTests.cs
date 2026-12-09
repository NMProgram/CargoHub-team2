namespace UnitTests;

using API.Models;
using API.Repositories;
using API.Services;

using Moq;

public class ItemPackagingServiceTests
{
    private readonly Mock<IRepository<ItemPackaging>> _mock = new Mock<IRepository<ItemPackaging>>();

    [Fact]
    public void GetAll_ReturnsAllPackagings()
    {
        // Given
        ItemPackaging[] packagings = [
            new ItemPackaging { Name = "Single" },
            new ItemPackaging { Name = "Multipack" }
        ];
        _mock.Setup(r => r.FindAll()).Returns(packagings);
        ItemPackagingService service = new ItemPackagingService(_mock.Object);
        // When
        ICollection<ItemPackaging> result = service.GetAll();
        // Then
        Assert.Equal(packagings, result);
    }

    [Fact]
    public void GetByID_Found_ReturnsPackageWithID()
    {
        // Given
        int id = 1;
        ItemPackaging packaging = new ItemPackaging { ID = id, Name = "Lorem ipsum" };
        _mock.Setup(r => r.FindFirst(p => p.ID == id)).Returns(packaging);
        ItemPackagingService service = new ItemPackagingService(_mock.Object);

        // When
        ItemPackaging? found = service.GetByID(id);

        // Then
        Assert.NotNull(found);
        Assert.Equal(packaging.ID, found.ID);
    }
}