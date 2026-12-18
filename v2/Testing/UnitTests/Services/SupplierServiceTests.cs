namespace UnitTests.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Bogoware.Monads;

using Moq;

public class SupplierServiceTests
{
    private readonly Mock<IRepository<Supplier>> _mock = new Mock<IRepository<Supplier>>();

    [Fact]
    public void GetAll_ReturnsAll()
    {
        // given
        ICollection<Supplier> suppliers = [SupplierFactory.ExampleSupplier1, SupplierFactory.ExampleSupplier2];
        _mock.Setup(s => s.FindAll(s => s.Items)).Returns(suppliers);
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
        _mock.Setup(s => s.FindAll(s => s.Items)).Returns([]);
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
        _mock.Setup(s => s.FindFirst(supplier => supplier.ID == id, s => s.Items)).Returns(supplier);
        SupplierService service = new SupplierService(_mock.Object);

        // when
        Maybe<SupplierResponse> result = service.GetByID(id);

        // then
        Assert.NotNull(result.Value);
        Assert.Equal(id, result.Value.ID);

    }


    [Fact]
    public void GetByID_DoesntExist()
    {
        // given
        int id = 1;
        _mock.Setup(s => s.FindFirst(supplier => supplier.ID == id, s => s.Items)).Returns((Supplier?)null);
        SupplierService service = new SupplierService(_mock.Object);

        // when
        Maybe<SupplierResponse> result = service.GetByID(id);

        // then
        Assert.True(result.IsNone);
    }

}