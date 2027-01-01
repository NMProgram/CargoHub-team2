namespace UnitTests.Controllers;

using API.Controllers;
using API.DTOs;
using API.Factories;
using API.Services;

using Microsoft.AspNetCore.Mvc;

using Moq;


public class SupplierControllerTests
{
    private readonly Mock<ISupplierService> _mock = new Mock<ISupplierService>();


    [Fact]
    public void GetAllSuppliers_ReturnOK()
    {
        // given
        ICollection<SupplierResponse> suppliers = [SupplierFactory.ToResponse(SupplierFactory.ExampleSupplier1), SupplierFactory.ToResponse(SupplierFactory.ExampleSupplier2)];
        _mock.Setup(s => s.GetAll()).Returns(suppliers);
        SuppliersController ctr = new SuppliersController(_mock.Object);

        // when
        IActionResult response = ctr.GetAll();

        // then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response);
        Assert.Equal(suppliers, httpResponse.Value);
    }

    [Fact]
    public void GetAllSuppliers_Empty_ReturnNoContent()
    {
        // given
        _mock.Setup(s => s.GetAll()).Returns([]);
        SuppliersController ctr = new SuppliersController(_mock.Object);

        // when
        IActionResult response = ctr.GetAll();

        // then
        Assert.IsType<NoContentResult>(response);
    }

    [Fact]
    public void GetSupplierById_ReturnOK()
    {
        // given
        SupplierResponse supplier = SupplierFactory.ToResponse(SupplierFactory.ExampleSupplier1);
        _mock.Setup(s => s.GetByID(supplier.ID)).Returns(supplier);
        SuppliersController ctr = new SuppliersController(_mock.Object);

        // when
        IActionResult response = ctr.GetByID(supplier.ID);

        // then
        OkObjectResult? httpResponse = Assert.IsType<OkObjectResult>(response);
        SupplierResponse? result = Assert.IsType<SupplierResponse>(httpResponse.Value);
        Assert.Equal(supplier, result);
    }

    [Fact]
    public void GetSupplierById_DoesntExist_ReturnNotFound()
    {
        // given
        _mock.Setup(s => s.GetByID(It.IsAny<Guid>())).Returns((SupplierResponse?)null);
        SuppliersController ctr = new SuppliersController(_mock.Object);

        // when
        IActionResult response = ctr.GetByID(It.IsAny<Guid>());

        // then
        Assert.IsType<NotFoundObjectResult?>(response);

    }

    [Fact]
    public void GetAllSupplieritems_ReturnOK()
    {
        // given
        ItemResponse[] items = [ItemFactory.ToResponse(ItemFactory.SummerSprinkles), ItemFactory.ToResponse(ItemFactory.KhaKaiSoep)];
        SupplierResponse supplier = SupplierFactory.WithItems(items);
        _mock.Setup(s => s.GetByID(supplier.ID)).Returns(supplier);

        SuppliersController ctr = new SuppliersController(_mock.Object);

        // when
        IActionResult result = ctr.GetAllSupplierItems(supplier.ID);

        // then
        OkObjectResult httpresponse = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(items, httpresponse.Value);

    }

    [Fact]
    public void GetAllSupplieritems_ReturnNoContent()
    {
        // given
        SupplierResponse supplier = SupplierFactory.WithItems([]);
        _mock.Setup(s => s.GetByID(supplier.ID)).Returns(supplier);
        SuppliersController ctr = new SuppliersController(_mock.Object);

        // when
        IActionResult response = ctr.GetAllSupplierItems(supplier.ID);

        // then
        Assert.IsType<NoContentResult>(response);

    }

    [Fact]
    public void GetAllSupplieritems_ReturnNotFound()
    {
        // given
        Guid id = Guid.NewGuid();
        _mock.Setup(s => s.GetByID(id)).Returns((SupplierResponse?)null);
        SuppliersController ctr = new SuppliersController(_mock.Object);

        // when
        IActionResult response = ctr.GetAllSupplierItems(id);

        // then
        Assert.IsType<NotFoundObjectResult>(response);
    }


}