namespace API.Services;

using Models;
using DTOs;

public interface IAddressService
{
    AddressResponse? GetByID(int id);
    ICollection<AddressResponse> GetAll();
    AddressResponse Add(CreateAddressRequest address);
    AddressResponse? Update(int id, UpdateAddressRequest address);
    bool Delete(int id);
}
