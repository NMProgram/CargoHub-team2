namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class ItemPreservationService : IItemPreservationService
{
    private readonly IRepository<ItemPreservation> _repo;

    public ItemPreservationService(IRepository<ItemPreservation> repo)
    {
        _repo = repo;
    }

    public Result<ItemPreservationResponse> Create(ItemPreservationRequest request)
    {
        throw new NotImplementedException();
    }

    public bool DeleteByID(Guid id)
    {
        throw new NotImplementedException();
    }

    public ICollection<ItemPreservationResponse> GetAll()
    {
        return [.. _repo.FindAll().Select(ItemPreservationFactory.ToResponse)];
    }

    public Maybe<ItemPreservationResponse> GetByID(Guid id)
    {
        ItemPreservation? preserve = _repo.FindFirst(preserve => preserve.ID == id);
        return preserve is null ? null : ItemPreservationFactory.ToResponse(preserve);
    }

    public Result<ItemPreservationResponse> UpdateByID(Guid id, ItemPreservationRequest request)
    {
        throw new NotImplementedException();
    }
}