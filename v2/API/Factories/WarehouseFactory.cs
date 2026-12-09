namespace API.Factories;

using API.DTOs;
using API.Models;

public static class WarehouseFactory
{
    public static WarehouseResponse ToResponse(Warehouse warehouse) => new WarehouseResponse
    {
        ID = warehouse.ID,
        AddressID = warehouse.AddressID,
        ContactID = warehouse.ContactID,
        Code = warehouse.Code,
        Name = warehouse.Name,
    };

    public static Warehouse ExampleWarehouse1 => new Warehouse
    {
        ID = 1,
        AddressID = 1,
        ContactID = 1,
        Code = "ABC-DEF",
        Name = "Jumbo Rotterdam",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    public static Warehouse ExampleWarehouse2 => new Warehouse
    {
        ID = 2,
        AddressID = 2,
        ContactID = 2,
        Code = "XYZ-ABC",
        Name = "Jumbo Den Haag",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };
}