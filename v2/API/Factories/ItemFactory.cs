using API.DTOs;
using API.Models;

namespace API.Factories;

public static class ItemFactory
{
    public static ItemResponse ToResponse(Item item) => new ItemResponse
    {
        ID = item.ID,
        Description = item.Description
    };
}