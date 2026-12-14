namespace API.Services;

using API.DTOs;

public interface ISupplierService
{
    ICollection<SupplierResponse> GetAll();
    SupplierResponse? GetByID(int id);

    ICollection<ItemResponse> GetAllSupplierItems(int id);


}