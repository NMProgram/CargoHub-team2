namespace API.Controllers;

using API.DTOs;
using API.Services;

public class ItemsController : APIController<ItemRequest, ItemResponse>
{
    public ItemsController(IItemService service) : base(service)
    {

    }

    protected override int GetID(ItemResponse response)
    {
        return response.ID;
    }

    protected override string GetNotFoundError(int id)
    {
        return $"No item with ID {id} was found.";
    }
}