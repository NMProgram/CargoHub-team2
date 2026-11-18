
namespace API.Services;

using Models;
using Repositories;
using DTOs;

public class AddressService(IRepository<Address> repo) : IAddressService
{
    public async Task<AddressResponse> Add(Address address)
    {
        repo.Add(address);
        await repo.SaveChanges();
        return ToResponse(address);
    }

    public void Delete(Address address)
    {
        repo.Delete(address);
    }

    public async Task<ICollection<Address>> GetAll()
    {
        return await repo.FindAll();
    }

    public async Task<Address?> GetByID(int id)
    {
        return await repo.FindFirst(a => a.ID.Equals(id));
    }

    public void Update(Address address)
    {
        repo.Update(address);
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