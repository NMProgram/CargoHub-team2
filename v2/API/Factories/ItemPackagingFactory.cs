namespace API.Factories;

using API.DTOs;
using API.Models;

public static class ItemPackagingFactory
{
    public static ItemPackagingResponse ToResponse(ItemPackaging packaging) => new ItemPackagingResponse
    {
        ID = packaging.ID,
        Name = packaging.Name
    };

    public static ItemPackaging Single => new ItemPackaging
    {
        ID = Guid.NewGuid(),
        Name = "Single",
        CreatedAt = new DateTime(2025, 08, 01, 15, 30, 26, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2025, 08, 01, 18, 19, 48, DateTimeKind.Utc),
    };

    public static ItemPackaging Multipack => new ItemPackaging
    {
        ID = Guid.NewGuid(),
        Name = "Multipack",
        CreatedAt = new DateTime(2025, 08, 01, 15, 30, 26, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2025, 08, 17, 12, 37, 04, DateTimeKind.Utc),
    };
}