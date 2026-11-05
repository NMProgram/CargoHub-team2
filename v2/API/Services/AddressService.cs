using API.Models;
using API.Repositories;

namespace API.Services;

public class AddressService(IRepository<Address> repo)
{
    public ICollection<Address> GetAddresses() => repo.GetAll();
}