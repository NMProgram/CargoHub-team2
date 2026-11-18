namespace API.Services;

using Models;
using Repositories;
using DTOs;
using System.Linq.Expressions;

public class AddressService(IRepository<Address> repo) : IAddressService
{
    public AddressResponse Add(CreateAddressRequest request)
    {
        Address address = new Address
        {
            StreetAddress = request.StreetAddress,
            City = request.City,
            Country = request.Country,
            ZipCode = request.ZipCode,
            Province = request.Province,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        repo.Add(address);
        repo.SaveChanges();
        return ToResponse(address);
    }

    public bool Delete(int id)
    {
        Address? found = repo.FindFirst(FindByPK(id));
        if (found is null)
        {
            return false;
        }

        repo.Delete(found);
        return repo.SaveChanges() >= 1;
    }

    public ICollection<AddressResponse> GetAll()
    {
        return repo.FindAll().Select(ToResponse).ToArray();
    }

    public AddressResponse? GetByID(int id)
    {
        Address? address = repo.FindFirst(FindByPK(id));
        return address is null ? null : ToResponse(address);
    }

    public AddressResponse? Update(int id, UpdateAddressRequest address)
    {
        Address? found = repo.FindFirst(FindByPK(id));
        if (found is null) 
        {
            return null;
        }

        found.StreetAddress = address.StreetAddress;
        found.ZipCode = address.ZipCode;
        found.Province = address.Province;
        found.City = address.City;
        found.Country = address.Country;
        found.UpdatedAt = DateTimeOffset.UtcNow;

        repo.SaveChanges();
        return ToResponse(found);
    }

    private static AddressResponse ToResponse(Address address) => new AddressResponse
    {
        ID = address.ID,
        StreetAddress = address.StreetAddress,
        ZipCode = address.ZipCode,
        Province = address.Province,
        City = address.City,
        Country = address.Country
    };

    private static Expression<Func<Address, bool>> FindByPK(int id) => a => a.ID == id;
}