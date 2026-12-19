namespace API.Factories;

using API.DTOs;
using API.Models;

public static class ItemPreservationFactory
{
    public static ItemPreservationResponse ToResponse(ItemPreservation preservation) => new ItemPreservationResponse
    {
        ID = preservation.ID,
        Name = preservation.Name
    };

    public static ItemPreservation Vers => new ItemPreservation
    {
        ID = Guid.NewGuid(),
        Name = "Vers",
        CreatedAt = new DateTime(2025, 08, 01, 15, 30, 26, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2025, 08, 15, 20, 20, 03, DateTimeKind.Utc),
    };

    public static ItemPreservation Houdbaar => new ItemPreservation
    {
        ID = Guid.NewGuid(),
        Name = "Houdbaar",
        CreatedAt = new DateTime(2025, 08, 01, 15, 30, 26, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2025, 08, 14, 08, 35, 01, DateTimeKind.Utc),
    };

    public static ItemPreservation Diepvries => new ItemPreservation
    {
        ID = Guid.NewGuid(),
        Name = "Diepvries",
        CreatedAt = new DateTime(2025, 08, 01, 15, 30, 26, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2025, 08, 16, 23, 31, 09, DateTimeKind.Utc),
    };
}
