namespace UnitTests.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Bogoware.Monads;

using Moq;


public class WarehouseServiceTests
{
    private readonly Mock<IRepository<Warehouse>> _mock = new Mock<IRepository<Warehouse>>();

    [Fact]
    public void GetAll_Warehouses_ReturnsAllWarehouses()
    {
        // Given
        Warehouse[] expected = [WarehouseFactory.ExampleWarehouse1, WarehouseFactory.ExampleWarehouse2];

        _mock.Setup(r => r.FindAll(w => w.Address, w => w.Contact, w => w.Locations)).Returns(expected);
        WarehouseService service = new WarehouseService(_mock.Object);

        // When
        ICollection<WarehouseResponse> results = service.GetAll();

        // Then
        Assert.Equal(expected.Select(WarehouseFactory.ToResponse), results);
    }

    [Fact]
    public void GetAll_NoWarehouses_ReturnsEmptyArray()
    {
        // Given
        Warehouse[] expected = [];
        _mock.Setup(r => r.FindAll(w => w.Address, w => w.Contact, w => w.Locations)).Returns(expected);
        WarehouseService service = new WarehouseService(_mock.Object);

        // When
        ICollection<WarehouseResponse> response = service.GetAll();

        // Then
        Assert.Empty(response);
    }


    [Fact]
    public void GetByID_Warehouse_ReturnsWarehouseWithID()
    {
        // Given
        Guid id = Guid.NewGuid();
        Warehouse expected = new Warehouse { ID = id, Code = "ABC-XYZ", Name = "Jumbo Den Haag", Address = AddressFactory.ExampleAddress1, Contact = ContactFactory.ExampleContact1 };
        _mock.Setup(r => r.FindFirst(warehouse => warehouse.ID == id, w => w.Address, w => w.Contact, w => w.Locations)).Returns(expected);
        WarehouseService service = new WarehouseService(_mock.Object);

        // When
        Maybe<WarehouseResponse> response = service.GetByID(id);

        // Then
        Assert.NotNull(response.Value);
        Assert.Equal(id, response.Value.ID);
    }

    [Fact]
    public void GetByID_NoWarehouse_ReturnsNull()
    {
        // Given
        Guid id = Guid.NewGuid();
        _mock.Setup(r => r.FindFirst(warehouse => warehouse.ID == id, w => w.Address, w => w.Contact, w => w.Locations)).Returns((Warehouse?)null);
        WarehouseService service = new WarehouseService(_mock.Object);

        // When
        Maybe<WarehouseResponse> response = service.GetByID(id);

        // Then
        Assert.True(response.IsNone);
    }

}