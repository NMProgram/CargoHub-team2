using API.Models;

namespace API.Services;

public interface IAddressService
{
    Task<Address?> GetByID(int id);
    Task<ICollection<Address>> GetAll();
    void Add(Address address);
    void Update(Address address);
    void Delete(Address address);
}
