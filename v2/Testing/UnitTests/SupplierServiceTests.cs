namespace UnitTests;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Moq;

public class SupplierServiceTests
{
    private readonly Mock<IRepository<Supplier>> _mock = new Mock<IRepository<Supplier>>();

    [Fact]
    public void GetAll_ReturnsAll()
    {
        // given
        ICollection<Supplier> suppliers = [SupplierFactory.ExampleSupplier1, SupplierFactory.ExampleSupplier2];
        _mock.Setup(s => s.FindAll()).Returns(suppliers);
        SupplierService service = new SupplierService(_mock.Object);

        // when
        ICollection<SupplierResponse>? result = service.GetAll();

        // then
        Assert.NotNull(result);
        Assert.Contains(result, s => s.Name == "Mo");
        Assert.Contains(result, s => s.Name == "Piet");

    }

    [Fact]
    public void GetAll_ReturnsEmpty()
    {
        // given 
        _mock.Setup(s => s.FindAll()).Returns([]);
        SupplierService service = new SupplierService(_mock.Object);

        // when
        ICollection<SupplierResponse>? result = service.GetAll();

        // then
        Assert.Empty(result);
        Assert.NotNull(result);
    }


    [Fact]
    public void GetByID_Exists()
    {
        // given
        int id = 2;
        Supplier supplier = SupplierFactory.ExampleSupplier2;
        _mock.Setup(s => s.FindFirst(s => s.ID == id)).Returns(supplier);
        SupplierService service = new SupplierService(_mock.Object);

        // when
        SupplierResponse? result = service.GetByID(id);

        // then
        Assert.NotNull(result);
        Assert.Equal(id, result.ID);

    }


    [Fact]
    public void GetByID_DoesntExist()
    {
        // given
        int id = 1;
        _mock.Setup(s => s.FindFirst(s => s.ID == It.IsAny<int>())).Returns((Supplier?)null);
        SupplierService service = new SupplierService(_mock.Object);

        // when
        SupplierResponse? result = service.GetByID(id);

        // then
        Assert.Null(result);
    }

    [Fact]
    public void GetAllSupplierItems_Exists()
    {
        // // given
        // int id = 1;
        // _mock.Setup(s => s.FindFirst)
    }

    [Fact]
    public void GetAllSupplierItems_DoesntExists()
    {
        
    }
}