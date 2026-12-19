namespace API.Services;

using API.DTOs;
using API.Errors;
using API.Factories;
using API.Models;
using API.Repositories;

using Bogoware.Monads;

public class WarehouseService : IWarehouseService
{
    private readonly IRepository<Warehouse> _warehouses;
    private readonly IRepository<Address> _addresses;
    private readonly IRepository<Contact> _contacts;

    public WarehouseService(IRepository<Warehouse> warehouses, IRepository<Address> addresses, IRepository<Contact> contacts)
    {
        _warehouses = warehouses;
        _addresses = addresses;
        _contacts = contacts;
    }

    public Result<WarehouseResponse> Create(WarehouseRequest request)
    {
        bool addressInUse = _warehouses.FindFirst(w => w.AddressID == request.AddressID) is not null;
        if (addressInUse)
        {
            return Result.Failure<WarehouseResponse>(new ConflictError($"Address `{request.AddressID}` is already in use."));
        }

        bool nameExists = _warehouses.FindFirst(w => w.Name.ToLower() == request.Name.ToLower()) is not null;
        if (nameExists)
        {
            return Result.Failure<WarehouseResponse>(new ConflictError($"A warehouse with the name `{request.Name}` already exists."));
        }

        Address? address = _addresses.FindFirst(a => a.ID == request.AddressID);
        if (address is null)
        {
            return Result.Failure<WarehouseResponse>($"No Address with ID `{request.AddressID}` exists.");
        }

        Contact? contact = _contacts.FindFirst(c => c.ID == request.ContactID);
        if (contact is null)
        {
            return Result.Failure<WarehouseResponse>($"No Contact with ID `{request.ContactID}` exists.");
        }

        Warehouse warehouse = new Warehouse
        {
            Name = request.Name,
            Code = request.Code,
            Address = address,
            Contact = contact
        };

        _warehouses.Add(warehouse);

        _warehouses.SaveChanges();

        return WarehouseFactory.ToResponse(warehouse);
    }

    public bool DeleteByID(Guid id)
    {
        throw new NotImplementedException();
    }

    public ICollection<WarehouseResponse> GetAll()
    {

        return [.. _warehouses.FindAll(w => w.Address, w => w.Contact, w => w.Locations).Select(WarehouseFactory.ToResponse)];
    }

    public Maybe<WarehouseResponse> GetByID(Guid id)
    {
        Warehouse? result = _warehouses.FindFirst(warehouse => warehouse.ID == id, w => w.Address, w => w.Contact, w => w.Locations);
        return result is not null ? WarehouseFactory.ToResponse(result) : null;
    }

    public Result<WarehouseResponse> UpdateByID(Guid id, WarehouseRequest request)
    {
        throw new NotImplementedException();
    }
}
