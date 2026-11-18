using API.Models;
using API.Repositories;

namespace API.Services;

public class AddressService(IRepository<Address> repo) : IAddressService
{
    public void Add(Address address)
    {
        repo.Add(address);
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
}