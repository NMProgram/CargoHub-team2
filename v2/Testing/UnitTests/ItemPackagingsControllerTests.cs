namespace UnitTests;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using static API.Factories.ItemPackagingFactory;

using Moq;

public class ItemPackagingsControllerTests
{
    private readonly Mock<IItemPackagingService> _mock = new Mock<IItemPackagingService>();

    [Fact]
    public void GetAll_ReturnsAllPackagings()
    {
        // Given
        ICollection<ItemPackagingResponse> packagings = [
            ToResponse(Single),
            ToResponse(Multipack)
        ];

        _mock.Setup(p => p.GetAll()).Returns(packagings);

        ItemPackagingsController ctr = new ItemPackagingsController(_mock.Object);

        // When
        ActionResult<ICollection<ItemPackagingResponse>> response = ctr.GetAll();

        // Then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(packagings, httpResponse.Value);
    }

    [Fact]
    public void GetAll_NoItems_ReturnsEmptyArray()
    {
        // Given
        _mock.Setup(p => p.GetAll()).Returns([]);

        ItemPackagingsController ctr = new ItemPackagingsController(_mock.Object);

        // When
        ActionResult<ICollection<ItemPackagingResponse>> response = ctr.GetAll();

        // Then
        Assert.IsType<NoContentResult>(response.Result);
    }
}
