namespace Tests;

using API.Models;
using API.Repositories;
using API.Services;
using Moq;

public class WarehouseTests
{
    [Fact]
    public void GetWarehouses_TwoWarehouses_ReturnsBothWarehouses()
    {
        // Given
        Warehouse[] warehouses = [
            new Warehouse(),
            new Warehouse() { Name = "Some Name" }
        ];

        var repo = new Mock<IRepository<Warehouse>>();
        repo.Setup(r => r.GetAll()).Returns(warehouses);

        WarehouseService service = new WarehouseService(repo.Object);

        // When
        ICollection<Warehouse> found = service.GetWarehouses();

        // Then
        Assert.Equal(warehouses, found);
        repo.Verify(r => r.GetAll(), Times.Once());
    }
}