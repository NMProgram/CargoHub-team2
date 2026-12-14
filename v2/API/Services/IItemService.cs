namespace API.Services;

using API.DTOs;

public interface IItemService
{
    ICollection<ItemResponse> GetAll();
    ItemResponse? GetByID(int id);
    ICollection<ItemResponse> GetByAssortment(int assortmentID);
    ICollection<ItemResponse> GetByPackaging(int packagingID);
    ICollection<ItemResponse> GetByPreservation(int preservationID);
}
