namespace API.Services;

using Models;
using Repositories;
using DTOs;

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
        Address? found = repo.FindFirst(a => a.ID == address.ID);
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
        Address? address = repo.FindFirst(a => a.ID == id);
        return address is null ? null : ToResponse(address);
    }

    public AddressResponse Update(Address address)
    {
        repo.Update(address);
        repo.SaveChanges();
        return ToResponse(address);
    }

    private static AddressResponse ToResponse(Address address) => new AddressResponse
    {
        StreetAddress = address.StreetAddress,
        ZipCode = address.ZipCode,
        Province = address.Province,
        City = address.City,
        Country = address.Country
    };
}