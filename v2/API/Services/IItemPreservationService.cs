namespace API.Services;

using API.DTOs;

public interface IItemPreservationService
{
    ICollection<ItemPreservationResponse> GetAll();
    ItemPreservationResponse? GetByID(int id);
}