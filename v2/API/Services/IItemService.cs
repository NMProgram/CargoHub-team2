namespace API.Services;

using API.DTOs;

public interface IItemService : IAPIService<ItemRequest, ItemResponse>
{
    ICollection<ItemResponse> GetByAssortment(Guid assortmentID);
    ICollection<ItemResponse> GetByPackaging(Guid packagingID);
    ICollection<ItemResponse> GetByPreservation(Guid preservationID);
}
