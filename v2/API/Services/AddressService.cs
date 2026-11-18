namespace API.Services;

using Models;
using Repositories;
using DTOs;
using System.Linq.Expressions;

public class AddressService(IRepository<Address> repo) : IAddressService
{
    public AddressResponse Add(Address address)
    {
        repo.Add(address);
        repo.SaveChanges();
        return ToResponse(address);
    }

    public bool Delete(Address address)
    {
        Address? found = repo.FindFirst(FindByPK(address.ID));
        if (found is null)
        {
            return false;
        }

        repo.Delete(address);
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

    public AddressResponse? Update(Address address)
    {
        Address? found = repo.FindFirst(FindByPK(address.ID));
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
        StreetAddress = address.StreetAddress,
        ZipCode = address.ZipCode,
        Province = address.Province,
        City = address.City,
        Country = address.Country
    };

    private static Expression<Func<Address, bool>> FindByPK(int id) => a => a.ID == id;
}