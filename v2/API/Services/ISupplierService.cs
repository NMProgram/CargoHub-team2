namespace API.Services;

using API.DTOs;

public interface ISupplierService
{
    ICollection<SupplierResponse> GetAll();
    SupplierResponse? GetByID(int id);


}