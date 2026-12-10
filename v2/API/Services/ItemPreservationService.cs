namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

public class ItemPreservationService : IItemPreservationService
{
    private readonly IRepository<ItemPreservation> _repo;

    public ItemPreservationService(IRepository<ItemPreservation> repo)
    {
        _repo = repo;
    }

    public ICollection<ItemPreservationResponse> GetAll()
    {
        return _repo.FindAll().Select(ItemPreservationFactory.ToResponse).ToArray();
    }

    public ItemPreservationResponse? GetByID(int id)
    {
        ItemPreservation? preserve = _repo.FindFirst(preserve => preserve.ID == id);
        return preserve is null ? null : ItemPreservationFactory.ToResponse(preserve);
    }
}