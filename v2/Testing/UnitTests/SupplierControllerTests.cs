using API.Controllers;
using API.DTOs;
using API.Services;
using API.Factories;
using API.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTests;
public class SupplierControllerTests
{
    private readonly Mock<ISupplierService> _mock = new Mock<ISupplierService>();


    [Fact]
    public void GetSupplierById_ReturnOK()
    {
        // given
        int id = It.IsAny<int>();
        SupplierResponse supplier = SupplierFactory.ToResponse(SupplierFactory.SupplierMo);
        _mock.Setup(s => s.GetByID(id)).Returns(supplier);
        SupplierController ctr = new SupplierController(_mock.Object);

        // when
        ActionResult<SupplierResponse>? response = ctr.GetByID(id);

        // then
        OkObjectResult? httpResponse = Assert.IsType<OkObjectResult>(response.Result);
        SupplierResponse? result = Assert.IsType<SupplierResponse>(httpResponse.Value);
        Assert.Equal(supplier, result);
    }

    [Fact]
    public void GetAllSuppliers_ReturnOK()
    {
        // given
        ICollection<SupplierResponse> suppliers = [SupplierFactory.ToResponse(SupplierFactory.SupplierMo), SupplierFactory.ToResponse(SupplierFactory.SupplierPieter)];
        _mock.Setup(s => s.GetAll()).Returns(suppliers);
        SupplierController ctr = new SupplierController(_mock.Object);

        // when
        ActionResult<ICollection<SupplierResponse>> response = ctr.GetAll();

        // then
        OkObjectResult httpResponse = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(suppliers, httpResponse.Value);
    }

    [Fact]
    public void GetSupplierById_DoesntExist_ReturnNotFound()
    {
        // given
        _mock.Setup(s => s.GetByID(It.IsAny<int>())).Returns((SupplierResponse?)null);
        SupplierController ctr = new SupplierController(_mock.Object);

        // when
        ActionResult<SupplierResponse>? response = ctr.GetByID(It.IsAny<int>());

        // then
        Assert.IsType<NotFoundObjectResult?>(response.Result);

    }

    [Fact]
    public void GetAllSuppliers_Empty_ReturnNoContent()
    {
        // given
        _mock.Setup(s => s.GetAll()).Returns([]);
        SupplierController ctr = new SupplierController(_mock.Object);

        // when
        ActionResult<ICollection<SupplierResponse>> response = ctr.GetAll();

        // then
        Assert.IsType<NoContentResult>(response.Result);
    }
}