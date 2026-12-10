namespace API.Services;

using API.DTOs;

public interface IItemAssortmentService
{
    ICollection<ItemAssortmentResponse> GetAll();
    ItemAssortmentResponse? GetByID(int id);
}
