namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class ClientService : IClientService
{
    private readonly IRepository<Client> _clients;
    private readonly IRepository<Address> _addresses;
    private readonly IRepository<Contact> _contacts;

    public ClientService(IRepository<Client> clients, IRepository<Address> addresses, IRepository<Contact> contacts)
    {
        _clients = clients;
        _addresses = addresses;
        _contacts = contacts;
    }

    public Result<ClientResponse> Create(ClientRequest request)
    {
        throw new NotImplementedException();
    }

    public bool DeleteByID(Guid id)
    {
        throw new NotImplementedException();
    }

    public ICollection<ClientResponse> GetAll()
    {

        return [.. _clients.FindAll().Select(ClientFactory.ToResponse)];
    }

    public Maybe<ClientResponse> GetByID(Guid id)
    {
        Client? result = _clients.FindFirst(client => client.ID == id);
        return result is not null ? ClientFactory.ToResponse(result) : null;
    }

    public Result<ClientResponse> UpdateByID(Guid id, ClientRequest request)
    {
        throw new NotImplementedException();
    }
}
