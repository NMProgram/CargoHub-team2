namespace API.Services;

using API.Models;

public interface IItemPackagingService
{
    ICollection<ItemPackaging> GetAll();
}