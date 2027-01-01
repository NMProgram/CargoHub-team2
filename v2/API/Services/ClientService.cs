namespace API.Services;

using API.DTOs;
using API.Errors;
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
        Client? withAddress = _clients.FindFirst(c => c.AddressID == request.AddressID);
        if (withAddress is not null)
        {
            return Result.Failure<ClientResponse>(new ConflictError($"Address `{request.AddressID}` is already used by another client."));
        }

        Address? address = _addresses.FindFirst(a => a.ID == request.AddressID);
        if (address is null)
        {
            return Result.Failure<ClientResponse>(new NotFoundError($"No address with ID `{request.AddressID}` was found."));
        }

        Contact? contact = _contacts.FindFirst(c => c.ID == request.ContactID);
        if (contact is null)
        {
            return Result.Failure<ClientResponse>(new NotFoundError($"No contact with ID `{request.ContactID}` was found."));
        }

        Client client = new Client
        {
            Address = address,
            Contact = contact,
            Name = request.Name,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        _clients.Add(client);

        _clients.SaveChanges();

        return Result.Success(ClientFactory.ToResponse(client));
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
