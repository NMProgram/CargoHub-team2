namespace API.Services;

using Models;

public interface IItemService
{
    ICollection<Item> GetAll();
    Item? GetByID(int id);
}
