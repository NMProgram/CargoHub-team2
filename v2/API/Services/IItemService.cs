namespace API.Services;

using API.DTOs;

public interface IItemService : IAPIService<ItemRequest, ItemResponse>
{
    ICollection<ItemResponse> GetByAssortment(int assortmentID);
    ICollection<ItemResponse> GetByPackaging(int packagingID);
    ICollection<ItemResponse> GetByPreservation(int preservationID);
}
