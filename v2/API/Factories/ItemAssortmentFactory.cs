namespace API.Factories;

using API.DTOs;
using API.Models;

public static class ItemAssortmentFactory
{
    public static ItemAssortmentResponse ToResponse(ItemAssortment assortment) => new ItemAssortmentResponse
    {
        ID = assortment.ID,
        Name = assortment.Name
    };

    public static ItemAssortment GroenteEnFruit => new ItemAssortment
    {
        ID = Guid.NewGuid(),
        Name = "Aardappelen, groente en fruit",
        CreatedAt = new DateTime(2025, 08, 01, 15, 30, 26, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2025, 08, 23, 22, 38, 58, DateTimeKind.Utc)
    };

    public static ItemAssortment BierEnWijn => new ItemAssortment
    {
        ID = Guid.NewGuid(),
        Name = "Bier en wijn",
        CreatedAt = new DateTime(2025, 08, 01, 15, 30, 26, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2025, 08, 05, 19, 25, 22, DateTimeKind.Utc)
    };

    public static ItemAssortment BroodEnGebak => new ItemAssortment
    {
        ID = Guid.NewGuid(),
        Name = "Brood en gebak",
        CreatedAt = new DateTime(2025, 08, 01, 15, 30, 26, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2025, 08, 29, 21, 09, 14, DateTimeKind.Utc)
    };
}