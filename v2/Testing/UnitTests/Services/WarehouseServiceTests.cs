namespace UnitTests.Services;

using API.DTOs;
using API.Errors;
using API.Factories;
using API.Models;
using API.Repositories;
using API.Services;

using Bogoware.Monads;

using Moq;

public class WarehouseServiceTests
{
    private readonly Mock<IRepository<Warehouse>> _warehouses = new Mock<IRepository<Warehouse>>();
    private readonly Mock<IRepository<Address>> _addresses = new Mock<IRepository<Address>>();
    private readonly Mock<IRepository<Contact>> _contacts = new Mock<IRepository<Contact>>();

    private static WarehouseRequest BaseRequest() => new WarehouseRequest
    {
        Name = "Name",
        Code = "XXX-XXX",
        AddressID = Guid.NewGuid(),
        ContactID = Guid.NewGuid()
    };

    [Fact]
    public void GetAll_Warehouses_ReturnsAllWarehouses()
    {
        // Given
        Warehouse[] expected = [WarehouseFactory.ExampleWarehouse1, WarehouseFactory.ExampleWarehouse2];

        _warehouses.Setup(r => r.FindAll(w => w.Address, w => w.Contact, w => w.Locations)).Returns(expected);
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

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
        _warehouses.Setup(r => r.FindAll(w => w.Address, w => w.Contact, w => w.Locations)).Returns(expected);
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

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
        _warehouses.Setup(r => r.FindFirst(warehouse => warehouse.ID == id, w => w.Address, w => w.Contact, w => w.Locations)).Returns(expected);
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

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
        _warehouses.Setup(r => r.FindFirst(warehouse => warehouse.ID == id, w => w.Address, w => w.Contact, w => w.Locations)).Returns((Warehouse?)null);
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        Maybe<WarehouseResponse> response = service.GetByID(id);

        // Then
        Assert.True(response.IsNone);
    }

    [Fact]
    public void Create_AddressNotFound_ReturnsFailure()
    {
        // Setup
        WarehouseRequest request = BaseRequest();

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        Result<WarehouseResponse> response = service.Create(request);

        // Then
        Assert.True(response.IsFailure);
        _addresses.Verify(r => r.FindFirst(a => a.ID == request.AddressID), Times.Once());
        _warehouses.Verify(r => r.SaveChanges(), Times.Never());
    }

    [Fact]
    public void Create_ContactNotFound_ReturnsFailure()
    {
        // Setup
        WarehouseRequest request = BaseRequest();

        _addresses.Setup(r => r.FindFirst(a => a.ID == request.AddressID))
            .Returns(AddressFactory.ExampleAddress1)
            .Verifiable();

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        Result<WarehouseResponse> response = service.Create(request);

        // Then
        Assert.True(response.IsFailure);
        _addresses.Verify();
        _contacts.Verify(r => r.FindFirst(c => c.ID == request.ContactID), Times.Once());
        _warehouses.Verify(r => r.SaveChanges(), Times.Never());
    }

    [Fact]
    public void Create_ValidWarehouse_AddsWarehouseAndReturnsSuccess()
    {
        // Setup
        WarehouseRequest request = BaseRequest();

        _addresses.Setup(r => r.FindFirst(a => a.ID == request.AddressID))
            .Returns(AddressFactory.ExampleAddress1)
            .Verifiable();

        _contacts.Setup(r => r.FindFirst(c => c.ID == request.ContactID))
            .Returns(ContactFactory.ExampleContact1)
            .Verifiable();

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        Result<WarehouseResponse> response = service.Create(request);

        // Then
        Assert.True(response.IsSuccess);
        _warehouses.Verify();
        _addresses.Verify();
        _contacts.Verify();
        _warehouses.Verify(r => r.SaveChanges(), Times.Once());
    }

    [Fact]
    public void Create_AddressInUse_ReturnsFailure()
    {
        // Setup
        WarehouseRequest request = BaseRequest();

        _warehouses.Setup(r => r.FindFirst(w => w.AddressID == request.AddressID))
            .Returns(WarehouseFactory.ExampleWarehouse1)
            .Verifiable();

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        Result<WarehouseResponse> response = service.Create(request);

        // Then
        Assert.True(response.IsFailure);
        Assert.IsType<ConflictError>(response.Error);
        _warehouses.Verify();
        _warehouses.Verify(r => r.SaveChanges(), Times.Never());
    }

    [Fact]
    public void Create_DuplicateName_ReturnsFailure()
    {
        // Setup
        WarehouseRequest request = BaseRequest();

        _warehouses.Setup(r => r.FindFirst(w => w.Name.ToLower() == request.Name.ToLower()))
            .Returns(WarehouseFactory.ExampleWarehouse1)
            .Verifiable();

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        Result<WarehouseResponse> response = service.Create(request);

        // Then
        Assert.True(response.IsFailure);
        Assert.IsType<ConflictError>(response.Error);
        _warehouses.Verify();
        _warehouses.Verify(r => r.SaveChanges(), Times.Never());
    }

    [Fact]
    public void Update_IDNotFound_ReturnsFailure()
    {
        // Setup
        Guid id = It.IsAny<Guid>();
        WarehouseRequest req = BaseRequest();

        _warehouses.Setup(r => r.FindFirst(w => w.ID == id, w => w.Address, w => w.Contact, w => w.Locations))
            .Returns(default(Warehouse))
            .Verifiable();

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        Result<WarehouseResponse> result = service.UpdateByID(id, req);

        // Then
        Assert.False(result.IsSuccess);
        Assert.IsType<NotFoundError>(result.Error);
        _warehouses.Verify();
        _warehouses.Verify(r => r.SaveChanges(), Times.Never());
    }

    [Fact]
    public void Update_AddressNotFound_ReturnsFailure()
    {
        // Setup
        Guid id = It.IsAny<Guid>();
        WarehouseRequest req = BaseRequest();

        _warehouses.Setup(r => r.FindFirst(w => w.ID == id, w => w.Address, w => w.Contact, w => w.Locations))
            .Returns(WarehouseFactory.ExampleWarehouse1);

        _addresses.Setup(r => r.FindFirst(a => a.ID == req.AddressID))
            .Returns(default(Address))
            .Verifiable();

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        Result<WarehouseResponse> result = service.UpdateByID(id, req);

        // Then
        Assert.False(result.IsSuccess);
        Assert.IsType<LogicError>(result.Error);
        _addresses.Verify();
        _warehouses.Verify(r => r.SaveChanges(), Times.Never());
    }

    [Fact]
    public void Update_AddressInUse_ReturnsFailure()
    {
        // Setup
        Guid id = It.IsAny<Guid>();
        WarehouseRequest req = BaseRequest();

        _warehouses.Setup(r => r.FindFirst(w => w.ID == id, w => w.Address, w => w.Contact, w => w.Locations))
            .Returns(WarehouseFactory.ExampleWarehouse1);

        _warehouses.Setup(r => r.FindFirst(w => w.AddressID == req.AddressID))
            .Returns(WarehouseFactory.ExampleWarehouse2)
            .Verifiable();

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        Result<WarehouseResponse> result = service.UpdateByID(id, req);

        // Then
        Assert.False(result.IsSuccess);
        Assert.IsType<ConflictError>(result.Error);
        _warehouses.Verify();
        _warehouses.Verify(r => r.SaveChanges(), Times.Never());
    }

    [Fact]
    public void Update_ContactNotFound_ReturnsFailure()
    {
        // Setup
        Guid id = It.IsAny<Guid>();
        WarehouseRequest req = BaseRequest();

        _warehouses.Setup(r => r.FindFirst(w => w.ID == id, w => w.Address, w => w.Contact, w => w.Locations))
            .Returns(WarehouseFactory.ExampleWarehouse1);

        _addresses.Setup(r => r.FindFirst(a => a.ID == req.AddressID))
            .Returns(AddressFactory.ExampleAddress1);

        _contacts.Setup(r => r.FindFirst(c => c.ID == req.ContactID))
            .Returns(default(Contact))
            .Verifiable();

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        Result<WarehouseResponse> result = service.UpdateByID(id, req);

        // Then
        Assert.False(result.IsSuccess);
        Assert.IsType<LogicError>(result.Error);
        _contacts.Verify();
        _warehouses.Verify(r => r.SaveChanges(), Times.Never());
    }

    [Fact]
    public void Update_NameAlreadyExists_ReturnsFailure()
    {
        // Setup
        Guid id = It.IsAny<Guid>();
        WarehouseRequest req = BaseRequest();

        _warehouses.Setup(r => r.FindFirst(w => w.ID == id, w => w.Address, w => w.Contact, w => w.Locations))
            .Returns(WarehouseFactory.ExampleWarehouse1);

        _warehouses.Setup(r => r.FindFirst(w => w.Name.ToLower() == req.Name.ToLower()))
            .Returns(WarehouseFactory.ExampleWarehouse2)
            .Verifiable();

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        Result<WarehouseResponse> result = service.UpdateByID(id, req);

        // Then
        Assert.False(result.IsSuccess);
        Assert.IsType<ConflictError>(result.Error);
        _warehouses.Verify();
        _warehouses.Verify(r => r.SaveChanges(), Times.Never());
    }

    [Fact]
    public void Update_ValidExistingWarehouse_ReturnsSuccessWithUpdatedWarehouse()
    {
        // Setup
        Guid id = Guid.NewGuid();
        Address address = AddressFactory.ExampleAddress1;
        Contact contact = ContactFactory.ExampleContact1;
        WarehouseRequest req = BaseRequest() with { AddressID = address.ID, ContactID = contact.ID };

        _warehouses.Setup(r => r.FindFirst(w => w.ID == id, w => w.Address, w => w.Contact, w => w.Locations))
            .Returns(WarehouseFactory.ExampleWarehouse1);

        _addresses.Setup(r => r.FindFirst(a => a.ID == req.AddressID))
            .Returns(address);

        _contacts.Setup(r => r.FindFirst(c => c.ID == req.ContactID))
            .Returns(contact);

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        Result<WarehouseResponse> result = service.UpdateByID(id, req);

        // Then
        _warehouses.Verify(r => r.SaveChanges(), Times.Once());

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);

        Assert.Equal(req.Name, result.Value.Name);
        Assert.Equal(req.Code, result.Value.Code);
        Assert.Equal(req.AddressID, result.Value.Address.ID);
        Assert.Equal(req.ContactID, result.Value.Contact.ID);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Delete_Found_DeletesWarehouseAndReturnsTrue(int totalDeleted)
    {
        // Setup
        Guid id = Guid.NewGuid();
        Warehouse exp = WarehouseFactory.ExampleWarehouse1;

        _warehouses.Setup(r => r.FindFirst(w => w.ID == id))
            .Returns(exp);
        
        _warehouses.Setup(r => r.SaveChanges())
            .Returns(totalDeleted)
            .Verifiable();

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        bool deleted = service.DeleteByID(id);

        // Then
        Assert.True(deleted);
        _warehouses.Verify();
        _warehouses.Verify(r => r.Delete(exp), Times.Once());
    }

    [Fact]
    public void Delete_NotFound_ReturnsFalse()
    {
        // Setup
        _warehouses.Setup(r => r.FindFirst(w => w.ID == It.IsAny<Guid>()))
            .Returns(default(Warehouse));

        // Given
        WarehouseService service = new WarehouseService(_warehouses.Object, _addresses.Object, _contacts.Object);

        // When
        bool deleted = service.DeleteByID(It.IsAny<Guid>());

        // Then
        Assert.False(deleted);
        _warehouses.Verify(r => r.Delete(It.IsAny<Warehouse>()), Times.Never());
        _warehouses.Verify(r => r.SaveChanges(), Times.Never());
    }
}
