namespace UnitTests;

using API.Models;
using API.Services;

public class ItemPackagingServiceTests
{
    [Fact]
    public void GetAll_ReturnsAllPackagings()
    {
        // Given
        ItemPackaging[] packagings = [
            new ItemPackaging { Name = "Single" },
            new ItemPackaging { Name = "Multipack" }
        ];
        ItemPackagingService service = new ItemPackagingService();
        // When
        ICollection<ItemPackaging> result = service.GetAll(packagings);
        // Then
        Assert.Equal(packagings, result);
    }
}