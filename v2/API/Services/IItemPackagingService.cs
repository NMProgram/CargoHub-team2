namespace API.Services;

using API.DTOs;

public interface IItemPackagingService
{
    ICollection<ItemPackagingResponse> GetAll();
}