namespace API.Services;

using Models;
using DTOs;

public interface IAddressService
{
    AddressResponse? GetByID(int id);
    ICollection<AddressResponse> GetAll();
    AddressResponse Add(Address address);
    AddressResponse? Update(Address address);
    bool Delete(Address address);
}
