namespace API.Controllers;

using Microsoft.AspNetCore.Mvc;

using API.DTOs;

public abstract class ItemCategoryController : APIController
{
    [HttpGet("{id:int}/items")]
    public IActionResult GetItemsWithCategory(int id)
    {
        IActionResult response = GetByID(id);
        if (response is NotFoundObjectResult)
        {
            return response;
        }

        return ToResponse(FetchItems(id));
    }

    protected abstract ICollection<ItemResponse> FetchItems(int categoryID);
}