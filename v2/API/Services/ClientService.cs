namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class ClientService : IClientService
{

    private readonly IRepository<Client> _repo;
    public ClientService(IRepository<Client> repo)
    {
        _repo = repo;
    }

    public Result<ClientResponse> Create(ClientRequest request)
    {
        throw new NotImplementedException();
    }

    public bool DeleteByID(int id)
    {
        throw new NotImplementedException();
    }

    public ICollection<ClientResponse> GetAll()
    {

        return [.. _repo.FindAll().Select(ClientFactory.ToResponse)];
    }

    public Maybe<ClientResponse> GetByID(int id)
    {
        Client? result = _repo.FindFirst(client => client.ID == id);
        return result is not null ? ClientFactory.ToResponse(result) : null;
    }

    public Result<ClientResponse> UpdateByID(int id, ClientRequest request)
    {
        throw new NotImplementedException();
    }
}
