namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

public class ClientService : IClientService
{

    private readonly IRepository<Client> _repo;
    public ClientService(IRepository<Client> repo)
    {
        _repo = repo;
    }

    public ICollection<ClientResponse> GetAll()
    {

        return [.. _repo.FindAll().Select(ClientFactory.ToResponse)];
    }

    public ClientResponse? GetByID(int id)
    {
        Client? result = _repo.FindFirst(client => client.ID == id);
        return result is not null ? ClientFactory.ToResponse(result) : null;
    }

}
