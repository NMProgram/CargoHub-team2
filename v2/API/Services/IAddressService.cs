namespace API.Services;

using Models;
using DTOs;

public interface IAddressService
{
    Task<Address?> GetByID(int id);
    Task<ICollection<Address>> GetAll();
    Task<AddressResponse> Add(Address address);
    void Update(Address address);
    void Delete(Address address);
}
