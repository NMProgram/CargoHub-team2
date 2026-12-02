namespace API.Services;

using API.DTOs;
using Models;

public interface IItemService
{
    ICollection<ItemResponse> GetAll();
    ItemResponse? GetByID(int id);
}
