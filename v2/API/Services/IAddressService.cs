namespace API.Services;

using Models;
using DTOs;

public interface IAddressService
{
    Address? GetByID(int id);
    ICollection<Address> GetAll();
    AddressResponse Add(Address address);
    AddressResponse Update(Address address);
    bool Delete(Address address);
}
