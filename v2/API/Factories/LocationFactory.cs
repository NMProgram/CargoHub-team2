namespace API.Factories;

using API.DTOs;
using API.Models;

public static class LocationFactory
{
    // Warehouse & Items are commented out till they've been made
    public static LocationResponse ToResponse(Location location) => new LocationResponse
    {
        ID = location.ID,
        WarehouseID = location.WarehouseID,
        Code = location.Code,
        Name = location.Name,
        // Warehouse = location.Warehouse,
        // Items = location.Items,
    };

    public static Location ExampleLocation1 => new Location
    {
        ID = 1,
        WarehouseID = 1,
        Code = "VGH-AMB-B12-R6-B7",
        Name = "Zone B, Aisle 2, Rack 4",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
        // Warehouse = null,
        // Items = [],
    };

    public static Location ExampleLocation2 => new Location
    {
        ID = 1,
        WarehouseID = 1,
        Code = "VGH-AMB-B12-R6-B7",
        Name = "Zone B, Aisle 2, Rack 4",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
        // Warehouse = null,
        // Items = [],
    };
}