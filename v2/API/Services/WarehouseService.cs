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
        Warehouse OnSuccess(Address address, Contact contact)
        {
            Warehouse warehouse = new Warehouse
            {
                Name = request.Name,
                Code = request.Code,
                Address = address,
                Contact = contact,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            _warehouses.Add(warehouse);

            _warehouses.SaveChanges();

            return warehouse;
        }

        return Validate(request, OnSuccess);
    }

    public bool DeleteByID(Guid id)
    {
        Warehouse? found = _warehouses.FindFirst(w => w.ID == id);
        if (found is null)
        {
            return false;
        }

        _warehouses.Delete(found);

        return _warehouses.SaveChanges() >= 1;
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
        Warehouse? found = _warehouses.FindFirst(w => w.ID == id);
        if (found is null)
        {
            return Result.Failure<WarehouseResponse>(new NotFoundError($"No warehouse with ID {id} was found."));
        }

        Warehouse OnSuccess(Address address, Contact contact)
        {
            found.Name = request.Name;
            found.Code = request.Code;
            found.Address = address;
            found.Contact = contact;
            found.UpdatedAt = DateTimeOffset.UtcNow;

            _warehouses.SaveChanges();

            return found;
        }

        return Validate(request, OnSuccess);
    }

    private Result<WarehouseResponse> Validate(WarehouseRequest req, Func<Address, Contact, Warehouse> onSuccess)
    {
        Warehouse? addressUsedBy = _warehouses.FindFirst(w => w.AddressID == req.AddressID);
        if (addressUsedBy is not null)
        {
            return Result.Failure<WarehouseResponse>(new ConflictError($"Address `{req.AddressID}` is already used by warehouse `{addressUsedBy.Name}`."));
        }

        bool nameExists = _warehouses.FindFirst(w => w.Name.ToLower() == req.Name.ToLower()) is not null;
        if (nameExists)
        {
            return Result.Failure<WarehouseResponse>(new ConflictError($"A warehouse with the name `{req.Name}` already exists."));
        }

        Address? address = _addresses.FindFirst(a => a.ID == req.AddressID);
        if (address is null)
        {
            return Result.Failure<WarehouseResponse>($"No Address with ID `{req.AddressID}` exists.");
        }

        Contact? contact = _contacts.FindFirst(c => c.ID == req.ContactID);
        if (contact is null)
        {
            return Result.Failure<WarehouseResponse>($"No Contact with ID `{req.ContactID}` exists.");
        }

        return Result.Success(WarehouseFactory.ToResponse(onSuccess(address, contact)));
    }
}
