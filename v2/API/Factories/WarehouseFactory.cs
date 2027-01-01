namespace API.Factories;

using API.DTOs;
using API.Models;

public static class WarehouseFactory
{
    public static WarehouseResponse ToResponse(Warehouse warehouse) => new WarehouseResponse
    {
        ID = warehouse.ID,
        Code = warehouse.Code,
        Name = warehouse.Name,
        Address = AddressFactory.ToResponse(warehouse.Address),
        Contact = ContactFactory.ToResponse(warehouse.Contact),
        Locations = warehouse.Locations.Select(LocationFactory.ToResponse).ToArray()
    };

    public static Warehouse ExampleWarehouse1 => new Warehouse
    {
        ID = Guid.NewGuid(),
        Code = "ABC-DEF",
        Name = "Jumbo Rotterdam",
        Address = AddressFactory.ExampleAddress1,
        Contact = ContactFactory.ExampleContact1,
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    public static Warehouse ExampleWarehouse2 => new Warehouse
    {
        ID = Guid.NewGuid(),
        Code = "XYZ-ABC",
        Name = "Jumbo Den Haag",
        Address = AddressFactory.ExampleAddress1,
        Contact = ContactFactory.ExampleContact1,
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    public static WarehouseResponse WithLocations(LocationResponse[] locations) => new WarehouseResponse
    {
        ID = Guid.NewGuid(),
        Code = "XYZ-ABC",
        Name = "Jumbo Den Haag",
        Locations = locations,
        Address = AddressFactory.ToResponse(AddressFactory.ExampleAddress1),
        Contact = ContactFactory.ToResponse(ContactFactory.ExampleContact1)
    };
}